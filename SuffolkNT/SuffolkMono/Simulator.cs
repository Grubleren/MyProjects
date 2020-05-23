using System;
namespace suffolk
{

public class Simulator : ISoundCard{

	public IntPtr[] output;
	private Random random;
	private int[] data;
	private int length;

	public Simulator(int length){
	this.length = length;
		output = new IntPtr[1];
		output[0] = Allocator.Allocate(length);
		data = new int[length];
		random = new Random();
	}
	
	public void Compute() {
		for (int i=0; i< length; i++){
			data[i] = (int)(1414 * /*Math.Sin(2 * Math.PI / length * 750 * 16 / 15 * i));*/ random.RandomGauss());
		}
		Allocator.Copy(data, output[0]);
//		try {
//			Thread.sleep(1000);
//		} catch (InterruptedException e) {
//		}
	}
	
	public IntPtr[] Output(){
		return output;
	}
}
}