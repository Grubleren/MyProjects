// dllMixed.h

#pragma once

	using namespace System;

namespace dllMixed {

	public ref class MyClass
	{

	public: 
		MyClass(void)
		{
		}
		static int Initialize(int i)
		{
			dllInjCsharpdll::Class1();

			return 10;
		}
	};

#pragma unmanaged
	extern "C"	
{
	__declspec(dllexport) int LoadDll();
}

#pragma managed

int LoadDll()
{
	return MyClass::Initialize(10);
}

}
