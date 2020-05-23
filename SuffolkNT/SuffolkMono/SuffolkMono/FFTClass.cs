using System;
namespace suffolk
{

public class FFTClass{

	public IntPtr[] Input;
	public IntPtr[] Output;
	Fft.State state;

	public FFTClass(int length){
		state = new Fft.State();
		state.M = 10;
		state.N = 1 << state.M;
		state.W = Allocator.Allocate(state.N);
		state.delayLine = Allocator.Allocate(state.N);
        state.count = 0;
        state.numberOfAverages = 10;
        state.length = length;
        state.autoSpectrumLength = (int)Math.Round((state.N / 2.56) + 1);
        Fft.Init(state);
		Output = new IntPtr[1];
		Output[0] = Allocator.Allocate((int)Math.Round((state.N / 2.56) + 1) * 2);
		Fft.Reset(Output[0], state);
	}

	public void Connect(IntPtr[] input) {
		Input = input;
	}

	public void Compute() {
		Fft.AutoSpectrum(Input[0], Output[0], state);
	}

	public void Reset() {
		Fft.Reset(Output[0], state);
	}
}
}