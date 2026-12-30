"""List processes whose command line matches a pattern. usage: python pslist.py <pattern>"""
import subprocess
import sys

pat = sys.argv[1] if len(sys.argv) > 1 else '.'
ps = ("Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -match '"
      + pat + "' } | ForEach-Object { '{0} :: {1}' -f $_.ProcessId, $_.CommandLine }")
out = subprocess.run(['powershell', '-NoProfile', '-Command', ps],
                     capture_output=True)
print(out.stdout.decode('utf-8', 'replace'))
print(out.stderr.decode('utf-8', 'replace')[:500])