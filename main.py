"""EDX Days: python3 main.py [a date | until <date> | between <date> and <date> | progress]

Kept so `python3 main.py` works as it always has. The code lives in the edx_days package.
"""
import sys

from edx_days.cli import main

if __name__ == "__main__":
    sys.exit(main())
