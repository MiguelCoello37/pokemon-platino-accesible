#!/usr/bin/env python3
"""Reads a main RAM dump of scripts/trace (docs/implementation/trace-kit.md).

  ram.py DUMP screen             the running screen's data
  ram.py DUMP tasks              the main task manager's tasks and their arguments
  ram.py DUMP hex ADDR [LEN]     bytes at an address
  ram.py DUMP find VALUE         where a 32-bit value is stored, such as a pointer

The addresses are the Spanish Platinum's, as the core's version table has them.
"""
import struct
import sys

MAIN_RAM = 0x02000000
SCREEN_DATA = 0x021BF880
MAIN_TASK_MANAGER = 0x021BF894

# SysTaskManager: the maximum (2 bytes) and the sentinel task. SysTask: the next one and its argument.
MANAGER_MAXIMUM = 0x00
MANAGER_SENTINEL = 0x04
TASK_NEXT = 0x08
TASK_ARGUMENT = 0x10


class Ram:
    def __init__(self, path):
        with open(path, "rb") as f:
            self.bytes = f.read()

    def contains(self, address, length=1):
        offset = address - MAIN_RAM
        return 0 <= offset and offset + length <= len(self.bytes)

    def read(self, address, length):
        if not self.contains(address, length):
            raise ValueError("0x%08X is outside main RAM" % address)
        offset = address - MAIN_RAM
        return self.bytes[offset:offset + length]

    def u16(self, address):
        return struct.unpack("<H", self.read(address, 2))[0]

    def u32(self, address):
        return struct.unpack("<I", self.read(address, 4))[0]

    def pointer(self, address):
        value = self.u32(address)
        return value if self.contains(value) else None

    def tasks(self):
        manager = self.pointer(MAIN_TASK_MANAGER)
        if manager is None:
            return
        sentinel = manager + MANAGER_SENTINEL
        task = sentinel
        for _ in range(self.u16(manager + MANAGER_MAXIMUM)):
            task = self.pointer(task + TASK_NEXT)
            if task is None or task == sentinel:
                return
            yield task, self.u32(task + TASK_ARGUMENT)

    def find(self, value):
        packed = struct.pack("<I", value)
        start = 0
        while (found := self.bytes.find(packed, start)) >= 0:
            if found % 4 == 0:
                yield MAIN_RAM + found
            start = found + 1


def number(text):
    return int(text, 0)


def main(args):
    if len(args) < 2:
        print(__doc__)
        return 2
    ram, command, rest = Ram(args[0]), args[1], args[2:]
    if command == "screen":
        print("0x%08X" % ram.u32(SCREEN_DATA))
    elif command == "tasks":
        for task, argument in ram.tasks():
            print("task 0x%08X  argument 0x%08X" % (task, argument))
    elif command == "hex":
        address = number(rest[0])
        data = ram.read(address, number(rest[1]) if len(rest) > 1 else 64)
        for row in range(0, len(data), 16):
            print("0x%08X  %s" % (address + row, data[row:row + 16].hex(" ")))
    elif command == "find":
        for address in ram.find(number(rest[0])):
            print("0x%08X" % address)
    else:
        print(__doc__)
        return 2
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
