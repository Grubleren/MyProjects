Feature: Wave IO

@mytag
Scenario: S1_Read a wave file
	Given a file Arlen.wav
	Then the file should be readable
	Then the file should have the sampling frequency 44100 Hz
	Then close the file

Scenario: S2_Read another wave file
	Given a file LinearSweep.wav
	Then the file should be readable
	Then the file should have the sampling frequency 65536 Hz
	Then the file should have the sweep time 20 s
	Then close the file
