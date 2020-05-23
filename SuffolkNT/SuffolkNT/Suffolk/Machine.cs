using System;
namespace suffolk
{
public class Machine  {

	ISoundCard soundCard;
	ISoundCard simulator;
	ISoundCard actualSoundSard;
	AWeighting aWeighting; 
	CWeighting cWeighting;
	CPBFilterbank cpbFilters3;
	SquarerBank squarersSpectra3;
	RMSDetectorBank rmsDetectorsSpectra3;
	LeqDetectorBank leqDetectorsSpectra3;
	CPBFilterbank cpbFilters1;
	SquarerBank squarersSpectra1;
	RMSDetectorBank rmsDetectorsSpectra1;
	LeqDetectorBank leqDetectorsSpectra1;
	SquarerBank squarersBroadBand;
	RMSDetectorBank rmsDetectorsBroadBand;
	LeqDetectorBank leqDetectorsBroadBand;
	PeakDetectorBank peakDetectorsBroadBand;
	Resampling48_51 upsampling;
	FFTClass fft;
	ILANCom lanCom;
	int fs;
	int recordLength;
	int length;

	public Machine(ILANCom lanCom, ISoundCard soundCard, int fs, int recordLength, int length){
		this.lanCom = lanCom;
		this.soundCard = soundCard;
		this.fs = fs;
		this.recordLength = recordLength;
		this.length = length;

        Detectors.recordLength = recordLength;
        Detectors.length = length;
	}

	public void run(){
		double fl = 25;
		double fu = 10000;

		simulator = (ISoundCard) new Simulator(length);
		cpbFilters3 = new CPBFilterbank(length, OctaveFilterType.ThirdOctave, fl, fu, fs);
		cpbFilters3.Initialize(3, length);
		squarersSpectra3 = new SquarerBank(recordLength, cpbFilters3.noFilters);
		rmsDetectorsSpectra3 = new RMSDetectorBank(1, length, cpbFilters3.noFilters);
		leqDetectorsSpectra3 = new LeqDetectorBank(cpbFilters3.noFilters);
		cpbFilters1 = new CPBFilterbank(length, OctaveFilterType.Octave, fl, fu, fs);
		cpbFilters1.Initialize(3, length);
		squarersSpectra1 = new SquarerBank(recordLength, cpbFilters1.noFilters);
		rmsDetectorsSpectra1 = new RMSDetectorBank(1, length, cpbFilters1.noFilters);
		leqDetectorsSpectra1 = new LeqDetectorBank(cpbFilters1.noFilters);
		aWeighting = new AWeighting(length); 
		cWeighting = new CWeighting(length);
		squarersBroadBand = new SquarerBank(recordLength, 1);
		rmsDetectorsBroadBand = new RMSDetectorBank(1, length, 1);
		leqDetectorsBroadBand = new LeqDetectorBank(1);
		peakDetectorsBroadBand = new PeakDetectorBank(1);
		upsampling = new Resampling48_51(length);
		fft  = new FFTClass(length * 16 / 15);

		actualSoundSard = simulator;

		Connect();
		Compute();
	}

	private void Connect() {
		aWeighting.Connect(actualSoundSard.Output());
		cWeighting.Connect(actualSoundSard.Output());
		cpbFilters3.Connect(actualSoundSard.Output());
		cpbFilters1.Connect(actualSoundSard.Output());
		upsampling.Connect(actualSoundSard.Output());
		fft.Connect(upsampling.Output);
		squarersSpectra3.Connect(cpbFilters3.Output);
		rmsDetectorsSpectra3.Connect(squarersSpectra3.Output); 
		leqDetectorsSpectra3.Connect(squarersSpectra3.Output);
		squarersSpectra1.Connect(cpbFilters1.Output);
		rmsDetectorsSpectra1.Connect(squarersSpectra1.Output); 
		leqDetectorsSpectra1.Connect(squarersSpectra1.Output);
		squarersBroadBand.Connect(aWeighting.Output);
		rmsDetectorsBroadBand.Connect(squarersBroadBand.Output);
		leqDetectorsBroadBand.Connect(squarersBroadBand.Output);
		peakDetectorsBroadBand.Connect(cWeighting.Output);
		lanCom.Connect(rmsDetectorsSpectra3.Output, 0);
		lanCom.Connect(leqDetectorsSpectra3.Output, 1);
		lanCom.Connect(rmsDetectorsSpectra1.Output, 2);
		lanCom.Connect(leqDetectorsSpectra1.Output, 3);
		lanCom.Connect(rmsDetectorsBroadBand.Output, 4);
		lanCom.Connect(leqDetectorsBroadBand.Output, 5);
		lanCom.Connect(peakDetectorsBroadBand.Output, 6);
		lanCom.Connect(fft.Output, 7);
	}

	private void Compute() {
		Console.WriteLine("Start");

		while (true){
			if (lanCom.ReadyForConnection())
				lanCom.WaitForConnection();
			if (lanCom.Connected()){
				actualSoundSard.Compute();
				DateTime t1 = DateTime.Now;
				aWeighting.Compute();
				cWeighting.Compute();
				cpbFilters3.Compute();
				cpbFilters1.Compute();
				upsampling.Compute();
				fft.Compute();
				squarersSpectra3.Compute();
				rmsDetectorsSpectra3.Compute();
				leqDetectorsSpectra3.Compute();
				squarersSpectra1.Compute();
				rmsDetectorsSpectra1.Compute();
				leqDetectorsSpectra1.Compute();
				squarersBroadBand.Compute();
				rmsDetectorsBroadBand.Compute();
				leqDetectorsBroadBand.Compute();
				peakDetectorsBroadBand.Compute();
				lanCom.Compute();
                DateTime t2 = DateTime.Now;
                Console.WriteLine(t2 - t1);
			}
		}
	}

}
}