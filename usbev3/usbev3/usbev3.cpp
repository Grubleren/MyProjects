// usbev3.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include <windows.h>
#include <basetyps.h>
#include <winioctl.h>
#include <setupapi.h>
#include <string.h>
#include <stdio.h>
#include <tchar.h>
#include <initguid.h>
#include <Usbiodef.h>

int _tmain(int argc, _TCHAR* argv[])
{
	GUID DiskGUID = GUID_DEVINTERFACE_USB_DEVICE;

	// We start at the "root" of the device tree and look for all
	// devices that match the interface GUID of a USB device
	HDEVINFO h = SetupDiGetClassDevs(&DiskGUID, NULL, NULL, DIGCF_PRESENT | DIGCF_DEVICEINTERFACE);
	if (h != INVALID_HANDLE_VALUE)
	{
		BOOL Success = TRUE;
		int i = 0;
		while (Success)
		{
			// create a Device Interface Data structure
			SP_DEVICE_INTERFACE_DATA dia;
			dia.cbSize = sizeof(SP_DEVICE_INTERFACE_DATA);

			// start the enumeration 
			Success = SetupDiEnumDeviceInterfaces(h, NULL, &DiskGUID, i, &dia);
			if (Success)
			{
				// create a DevInfo Data structure
				SP_DEVINFO_DATA da;
				da.cbSize = sizeof(SP_DEVINFO_DATA);

				DWORD nRequiredSize = 0;
				BOOL Result = SetupDiGetDeviceInterfaceDetail(h, &dia, NULL, NULL, &nRequiredSize, &da);

				// create a Device Interface Detail Data structure plus some extra space, use nRequiredSize for exact size
				BYTE *bdidd = (BYTE*)malloc(nRequiredSize);
				PSP_DEVICE_INTERFACE_DETAIL_DATA pdidd = (PSP_DEVICE_INTERFACE_DETAIL_DATA)bdidd;
				pdidd->cbSize = sizeof(SP_DEVICE_INTERFACE_DETAIL_DATA);

				// now we can get some more detailed information
				Result = SetupDiGetDeviceInterfaceDetail(h, &dia, pdidd, nRequiredSize, NULL, &da);
				DWORD Error = GetLastError();

				if (Result)
				{
					_tprintf(_T("%s\n"), pdidd->DevicePath);
				}
				free(bdidd);
				printf("");
			}
			printf("");
			i++;
		}
		printf("");
	}
	SetupDiDestroyDeviceInfoList(h);
  
	//TCHAR* name = _T("\\\\?\\usb#vid_0694&pid_0005#00165362F12B#{745a17a0-74d3-11d0-b6fe-00a0c90f57da}"); // wrong GUID
	TCHAR* path = _T("\\\\?\\usb#vid_0694&pid_0005#00165362f12b#{a5dcbf10-6530-11d2-901f-00c04fb951ed}");

	HANDLE h1 = CreateFile(path,
		GENERIC_WRITE,
		FILE_SHARE_WRITE,
		NULL,
		OPEN_EXISTING,
		0,
		NULL);
	DWORD Err = GetLastError();
	printf("");
	
	return 0;
}

