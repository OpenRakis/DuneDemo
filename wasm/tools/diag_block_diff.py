"""Diff the model's scanned ES block (from browser diag) vs the true decoded
INTDS payload; locate divergence runs and identify foreign content."""
import sys, os, glob
sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".."))
import sqz_probe

MODEL_HEX = ("0E0100010000003027040E27030D26030D24030C23030C22020B21020B20020B"
             "1F010A1E010A1D01091C01091A010919010818010817010716000715000614000613"
             "00061200051100050F00040E00040D00040C00030B00030A00020900020800020700"
             "0206000106000105000104000004000003000002000001000000B00F291B072B1C07"
             "2D1E082F1F0831210933220936240A3A28053F2D113F31163F361B3F391E3E391C3E"
             "391B3F3B27D00E100A021B1104221605271A062D1D073322053F2D0A3A28113F31E1"
             "10251408370B0B2908081B05050D02023F37203E361F3D351E3D351E3C341D3B331D"
             "3B331C3A321C39311B39311B332715FFFFE9091C78140E38A43CDF430A48DA4AED4D07"
             "4F7E518D52408160AFA60001B0BB0FBF00A71600BBCBBFCCCC0EC100A80007BDFFFFAF"
             "7A34C6ECC200AA0001D0FBFEFF05AC47233262ECC300AD0002D0FFCBCAFEFF07CFCA47"
             "32423463ECC400AE0001DDABA7FDFF09CFAC7A443324243463ECC500EB0000E0FCEECE"
             "0006D000DD7CAAEAEEFEFF0BDFADCA4722333344243364ECDC0002B0CA5505EF00EF00"
             "F6EED10018D0DDCCAC7AECEEEEFFFFDFDDAAAA4C444242334344344364A6DF1600D0CD"
             "AAAC5566EF00F100FEEEFAFF04EFEECCEE0ED5001BD0BB7B77FACFCCACCBCCBBABAAAA"
             "7A343333344324134444334465A7E30009F0FFDFDDABCA7A556556F000F400")


def main():
    model = bytes.fromhex(MODEL_HEX)
    data = open(os.path.join(sqz_probe.DEMO, "INTDS.SQZ"), "rb").read()
    body = open(sqz_probe.EXE, "rb").read()[sqz_probe.BODY_FILE_START:sqz_probe.BODY_FILE_END + 1]
    dec = bytes(sqz_probe.decode_sqz(data, body)[0:data[0] | (data[1] << 8)])
    print("model len", len(model), "true len", len(dec))
    runs = []
    i = 0
    n = min(len(model), len(dec))
    while i < n:
        eq = model[i] == dec[i]
        j = i
        while j < n and (model[j] == dec[j]) == eq:
            j += 1
        runs.append((i, j, eq))
        i = j
    print("diff runs:")
    for s, e, q in runs:
        tag = "EQ  " if q else "DIFF"
        print(f"  {s:#06x}-{e:#06x} {tag} len={e - s}")
        if not q:
            print(f"    model: {model[s:min(e, s + 24)].hex(' ')}")
            print(f"    true : {dec[s:min(e, s + 24)].hex(' ')}")
    # For each DIFF run in the model, try to locate the model bytes inside every
    # other decoded asset (foreign content = another file's decode landing here).
    other = {}
    for p in glob.glob(os.path.join(sqz_probe.DEMO, "*.SQZ")):
        name = os.path.splitext(os.path.basename(p))[0]
        if name == "INTDS":
            continue
        try:
            raw = open(p, "rb").read()
            w0 = raw[0] | (raw[1] << 8)
            d2 = bytes(sqz_probe.decode_sqz(raw, body)[0:w0])
            other[name] = d2
        except Exception as ex:
            print("decode fail", name, ex)
    for s, e, q in runs:
        if q:
            continue
        needle = model[s:min(e, s + 8)]
        hits = []
        for name, d2 in other.items():
            i = d2.find(needle)
            while i >= 0 and len(hits) < 6:
                hits.append((name, hex(i)))
                i = d2.find(needle, i + 1)
        print(f"DIFF run {s:#x}: model needle {needle.hex(' ')} found in: {hits}")


if __name__ == "__main__":
    main()