//------------------------------------------------------------------------------
//
// (C) Brüel & Kjær Sound And Vibration A/S
//
// File Name    : Platform\Hardware\SoundCard\NT\SoundCardControl\AssemblyInfo.cs
// Project      : Platform SoundCard Control
// Namespace    : BK.Platform.Hardware
//
// Description  : Defines assembly level settings.
//                
// Dependencies : SoundCardControl V1.0.0.0 for Windows NT/2000/XP depends on:
//                   SoundCardWin32 V1.0.0.0
// 
//------------------------------------------------------------------------------

#if ! PLATFORM_NT
    #error This file must be compiled for the Windows NT family only (the PLATFORM_NT symbol must be defined)
#endif

using System;
using System.Reflection;
using System.Runtime.CompilerServices;

// General Information about an assembly is controlled through the following 
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("SoundCardControl API for playing to/recording from sound card")]
[assembly: AssemblyDescription("BK Platform .NET API playing to and recording from sound card")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Brüel & Kjær Sound & Vibration Measurement A/S")]
[assembly: AssemblyProduct("B&K Platform - Windows NT")]
[assembly: AssemblyCopyright("Copyright Brüel & Kjær Sound & Vibration Measurement A/S")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Version information for an assembly consists of the following four values:
//
//      Major Version
//      Minor Version 
//      Build Number
//      Revision
//
// You must specify all the values and update the version numbers when a
// logically different assembly is released.
// Update the build number when a new compatible version has been made, which
// does not require recompilation of dependent assemblies.
[assembly: AssemblyVersion("1.0.0.0")]

// Mark this assembly as conform to the Common Language Specification.
// This makes the assembly usable from the other .NET languages.
[assembly: CLSCompliant(true)]

// The 'AssemblyInformationalVersion' denotes the 'Product' version number.
// This may be viewed using 'Properties' for a DLL/EXE from the file explorer.
// If omitted, it defaults to the value of the 'AssemblyVersion'.
[assembly: System.Reflection.AssemblyInformationalVersion("3.8.0.0")]

// The 'AssemblyFileVersion' denotes the Win32 version number.
// This may be viewed using 'Properties' for a DLL/EXE from the file explorer.
// If omitted, it defaults to the value of the 'AssemblyVersion'.
//
// The major and minor part of this version number should be identical to
// the corresponding part of the 'AssemblyVersion'
//
// The B&K Platform Build increments this version number.
[assembly: System.Reflection.AssemblyFileVersion("4.3.0.39")]
