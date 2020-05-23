#include "Main.h"
#include "stdlib.h"
#include "stdio.h"

Main::Main()
{

	random = new Random();

	sources = (Source**)malloc(nSources * 4);

	for (int j = 0; j < nSources; j++)
		sources[j] = new Source(j);

	nodes = (Node***)malloc(nLayer * 4);

	nodes[0] = (Node**)malloc(nRow * 4);
	for (int j = 0; j < nRow; j++)
	{
		nodes[0][j] = new Node(0, j, nSources);
	}

	for (int i = 1; i < nLayer; i++)
	{
		nodes[i] = (Node**)malloc(nRow * 4);
		for (int j = 0; j < nRow; j++)
		{
			nodes[i][j] = new Node(i, j, nRow);
		}
	}

	terminal = new Terminal(nRow, nResults);
}

void Main::Start()
{
	while (true)
	{
		Initialize();
		Learn();
		Test();
	}
}

void Main::Test()
{
	int nTest = 100;

	int nError = 0;

	for (int k = 0; k < nTest; k++)
	{
		for (int j = 0; j < nSources; j++)
			sources[j]->output = 100 * random->RandomDouble();

		double max = 0;
		for (int i = 0; i < nSources; i++)
			if (sources[i]->output > max)
				max = sources[i]->output;

		double sum = sources[0]->output + sources[1]->output + sources[2]->output;
		double diff = sum - 2 * max;

		double alowedDeviation = 1;
		int expected = 0;
		if (diff > alowedDeviation)
			expected = 0;
		else if (diff < alowedDeviation && diff > -alowedDeviation)
			expected = 1;
		else
			expected = 2;

		for (int i = 0; i < nLayer; i++)
			for (int j = 0; j < nRow; j++)
			{
				nodes[i][j]->Process();
			}
		terminal->Process();

		int found = 0;
		max = 0;
		for (int i = 0; i < terminal->nY; i++)
			if (terminal->Y[i] > max)
			{
				max = terminal->Y[i];
				found = i;
			}

		for (int i = 0; i < terminal->nY; i++)
		    printf("%8.3f", terminal->Y[i]);

		printf("%8d%6d%6d", expected == found, expected, found);
		for (int i = 0; i < nSources; i++)
		    printf("%8.1f", sources[i]->output);
		printf("%8.1f", diff);

		printf("\n");

		if (expected != found)
			nError++;
	}
	printf("Error rate: %3.1f\n", 100.0 * nError / nTest);
}

void Main::Learn()
{
	int nAvg = 100;

	for (int m = 0; m < 10000; m++)
	{
		for (int l = 0; l < nAvg; l++)
		{
			LearnVector();

			// Process
			for (int i = 0; i < nLayer; i++)
				for (int j = 0; j < nRow; j++)
					nodes[i][j]->Process();
			terminal->Process();

			// Update
			terminal->Update();
			for (int i = nLayer - 1; i >= 0; i--)
				for (int j = 0; j < nRow; j++)
					nodes[i][j]->Update();
		}

		// Update weight and bias
		for (int i = 0; i < nLayer; i++)
		{
			for (int j = 0; j < nRow; j++)
			{
				nodes[i][j]->B -= nodes[i][j]->deltaB / 2 / nAvg;
				for (int k = 0; k < nodes[i][j]->nW; k++)
					nodes[i][j]->W[k] -= nodes[i][j]->deltaW[k] / 2 / nAvg;
			}

			for (int j = 0; j < nRow; j++)
			{
				nodes[i][j]->deltaB = 0;
				for (int k = 0; k < nodes[i][j]->nW; k++)
					nodes[i][j]->deltaW[k] = 0;
			}
		}
	}
}

void Main::LearnVector()
{
	for (int j = 0; j < nSources; j++)
		sources[j]->output = 100 * random->RandomDouble();

	double max = 0;
	for (int i = 0; i < nSources; i++)
		if (sources[i]->output > max)
			max = sources[i]->output;

	double sum = sources[0]->output + sources[1]->output + sources[2]->output;
	double diff = sum - 2 * max;

	double alowedDeviation = 1;
	if (diff > alowedDeviation)
		terminal->SetExpected(0);
	else if (diff < alowedDeviation && diff > -alowedDeviation)
		terminal->SetExpected(1);
	else
		terminal->SetExpected(2);
}

void Main::Initialize()
{
	// connect layers
	for (int j = 0; j < nRow; j++)
		for (int k = 0; k < nSources; k++)
		{
			nodes[0][j]->inputNodes[k] = sources[k];
		}

	for (int i = 1; i < nLayer; i++)
		for (int j = 0; j < nRow; j++)
			for (int k = 0; k < nodes[i][j]->nW; k++)
			{
				nodes[i][j]->inputNodes[k] = nodes[i - 1][k];
			}

	for (int k = 0; k < terminal->nW; k++)
		terminal->inputNodes[k] = nodes[nLayer - 1][k];

	// init weights and bias
	for (int i = 0; i < nLayer; i++)
		for (int j = 0; j < nRow; j++)
		{
			nodes[i][j]->B = random->RandomGauss();
			for (int k = 0; k < nodes[i][j]->nW; k++)
			{
				nodes[i][j]->W[k] = random->RandomGauss();
			}
		}
}
