# Literal speech text

[Docs](../../index.md) · [Architecture](../index.md)

**When it applies:** any plan that makes the project say something.

## The smell

A string written in the code that the player will hear, instead of a message
id whose text comes from the localizable table. The text the game itself
shows, decoded from the ROM, isn't the smell.

## The general test

If the project's language rule changed ([vision principle 5](../../vision.md#design-principles):
the ROM's language, then Windows', then English), would this text have to be
edited in code? If yes, it is the smell.

## What to do

Emit a `MessageId` and add its text to the string table, in every language
provided.

## In a plan

`literal-speech-text: ok` when every project message goes through an id;
`n/a` when the plan says nothing new.
