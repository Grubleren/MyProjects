The file esweep20uni.wav and the other files recorded in the university have the following properties

fs = 65536 Hz
fstart = 20 Hz
fstop = 20 kHz
total Sweep time = 20 s

The file has no sweep chunck

fadeintime = 1s
fadeout time 1s

Giving beta = 1/20*ln(20000/20)

In order to use the file with the current analysis method (IR calculated from esweep) No. periods must be set to 3, otherwise the final sampling rate for the impulse response will be incorrect. Even with this setting the sampling frequency is not quite correct 2^17 * 3 / 2 * beta = 67906 Hz. This is 3.6 % higher than the sampling frequency obtained using the FFT method (65536 Hz)

Normally beta should be selected to a nice number e.g. 0.5 and compensated for the sampling frequency being different from 2^16.