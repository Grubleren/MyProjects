using System;
namespace suffolk
{

public class IIRFactory{
	public Iiir Create(int type){
		switch (type){
		case 3:
			return new IIRCInt();
		}
		return null;
	}

	private class IIRCInt : Iiir{
        int size;
		public void Initialize(BiQuad[] biQuads){
			int noBiQuads = biQuads.Length;
			int noBits = 30;
			size = 1 + (5 + 2) * noBiQuads;
			int[] stateInt = new int[size];

			stateInt[0] = noBiQuads;
			for (int i = 0; i < noBiQuads; i++){
				BiQuad biQuad = biQuads[i];

				int index = 1 + 5 * i;
				stateInt[index]     = (int)(biQuad.a1 * (1 << noBits)); 
				stateInt[index + 1] = (int)(biQuad.a2 * (1 << noBits)); 
				stateInt[index + 2] = (int)(biQuad.b0 * (1 << noBits)); 
				stateInt[index + 3] = (int)(biQuad.b1 * (1 << noBits));
				stateInt[index + 4] = (int)(biQuad.b2 * (1 << noBits));

				index = 1 + 5 * noBiQuads + 2 * i;
				stateInt[index]     = 0;
				stateInt[index + 1] = 0;
			}

			state = Iirfilter.BiQuads(stateInt);
		}

		public void Free(){
			Allocator.Free(size, state);
		}

		public void Iir(int length, IntPtr input, IntPtr output){
			Iirfilter.Filter(length, input, output, state);
		}

		IntPtr state;
	}
}

public interface Iiir{
	void Initialize(BiQuad[] biQuads);
	void Free();
	void Iir(int length, IntPtr input, IntPtr output);
}
}