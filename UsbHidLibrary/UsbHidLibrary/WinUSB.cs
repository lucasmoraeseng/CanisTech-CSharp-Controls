using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace UsbHidLibrary
{
    public class WinUSB
    {

		
		#region Constants

		// Required constants, pointers, handles and variables 
		public IntPtr HidHandle = new IntPtr();             // file handle for a Hid devices
		public IntPtr hDevInfo = new IntPtr();              // handle for the device infoset
		public string DevicePathName = "";

		[Flags]
		public enum DiGetClassFlags : uint
		{
			DIGCF_DEFAULT = 0x00000001,  // only valid with DIGCF_DEVICEINTERFACE
			DIGCF_PRESENT = 0x00000002,
			DIGCF_ALLCLASSES = 0x00000004,
			DIGCF_PROFILE = 0x00000008,
			DIGCF_DEVICEINTERFACE = 0x00000010,
		}

		public const int DIDD_BUFFER_SIZE = 256;

		const int HIDP_STATUS_SUCCESS = 1114112;
		const int DEVICE_PATH = 260;
		const int INVALID_HANDLE_VALUE = -1;

		/// <summary>Windows message sent when a device is inserted or removed</summary>
		public const int WM_DEVICECHANGE = 0x0219;
		/// <summary>WParam for above : A device was inserted</summary>
		public const int DEVICE_ARRIVAL = 0x8000;
		/// <summary>WParam for above : A device was removed</summary>
		public const int DEVICE_REMOVECOMPLETE = 0x8004;

		/// <summary>Used when registering for device insert/remove messages : specifies the type of device</summary>
		protected const int DEVTYP_DEVICEINTERFACE = 0x05;
		/// <summary>Used when registering for device insert/remove messages : we're giving the API call a window handle</summary>
		protected const int DEVICE_NOTIFY_WINDOW_HANDLE = 0;

		[Flags]
		public enum EFileAccess : uint
		{
			//
			// Standart Section
			//

			AccessSystemSecurity = 0x1000000,   // AccessSystemAcl access type
			MaximumAllowed = 0x2000000,     // MaximumAllowed access type

			Delete = 0x10000,
			ReadControl = 0x20000,
			WriteDAC = 0x40000,
			WriteOwner = 0x80000,
			Synchronize = 0x100000,

			StandardRightsRequired = 0xF0000,
			StandardRightsRead = ReadControl,
			StandardRightsWrite = ReadControl,
			StandardRightsExecute = ReadControl,
			StandardRightsAll = 0x1F0000,
			SpecificRightsAll = 0xFFFF,

			FILE_READ_DATA = 0x0001,        // file & pipe
			FILE_LIST_DIRECTORY = 0x0001,       // directory
			FILE_WRITE_DATA = 0x0002,       // file & pipe
			FILE_ADD_FILE = 0x0002,         // directory
			FILE_APPEND_DATA = 0x0004,      // file
			FILE_ADD_SUBDIRECTORY = 0x0004,     // directory
			FILE_CREATE_PIPE_INSTANCE = 0x0004, // named pipe
			FILE_READ_EA = 0x0008,          // file & directory
			FILE_WRITE_EA = 0x0010,         // file & directory
			FILE_EXECUTE = 0x0020,          // file
			FILE_TRAVERSE = 0x0020,         // directory
			FILE_DELETE_CHILD = 0x0040,     // directory
			FILE_READ_ATTRIBUTES = 0x0080,      // all
			FILE_WRITE_ATTRIBUTES = 0x0100,     // all

			//
			// Generic Section
			//

			GenericRead = 0x80000000,
			GenericWrite = 0x40000000,
			GenericExecute = 0x20000000,
			GenericAll = 0x10000000,

			SPECIFIC_RIGHTS_ALL = 0x00FFFF,
			FILE_ALL_ACCESS =
			StandardRightsRequired |
			Synchronize |
			0x1FF,

			FILE_GENERIC_READ =
			StandardRightsRead |
			FILE_READ_DATA |
			FILE_READ_ATTRIBUTES |
			FILE_READ_EA |
			Synchronize,

			FILE_GENERIC_WRITE =
			StandardRightsWrite |
			FILE_WRITE_DATA |
			FILE_WRITE_ATTRIBUTES |
			FILE_WRITE_EA |
			FILE_APPEND_DATA |
			Synchronize,

			FILE_GENERIC_EXECUTE =
			StandardRightsExecute |
			  FILE_READ_ATTRIBUTES |
			  FILE_EXECUTE |
			  Synchronize
		}

		[Flags]
		public enum EFileShare : uint
		{
			/// <summary>
			///
			/// </summary>
			None = 0x00000000,
			/// <summary>
			/// Enables subsequent open operations on an object to request read access.
			/// Otherwise, other processes cannot open the object if they request read access.
			/// If this flag is not specified, but the object has been opened for read access, the function fails.
			/// </summary>
			Read = 0x00000001,
			/// <summary>
			/// Enables subsequent open operations on an object to request write access.
			/// Otherwise, other processes cannot open the object if they request write access.
			/// If this flag is not specified, but the object has been opened for write access, the function fails.
			/// </summary>
			Write = 0x00000002,
			/// <summary>
			/// Enables subsequent open operations on an object to request delete access.
			/// Otherwise, other processes cannot open the object if they request delete access.
			/// If this flag is not specified, but the object has been opened for delete access, the function fails.
			/// </summary>
			Delete = 0x00000004
		}

		public enum ECreationDisposition : uint
		{
			/// <summary>
			/// Creates a new file. The function fails if a specified file exists.
			/// </summary>
			New = 1,
			/// <summary>
			/// Creates a new file, always.
			/// If a file exists, the function overwrites the file, clears the existing attributes, combines the specified file attributes,
			/// and flags with FILE_ATTRIBUTE_ARCHIVE, but does not set the security descriptor that the SECURITY_ATTRIBUTES structure specifies.
			/// </summary>
			CreateAlways = 2,
			/// <summary>
			/// Opens a file. The function fails if the file does not exist.
			/// </summary>
			OpenExisting = 3,
			/// <summary>
			/// Opens a file, always.
			/// If a file does not exist, the function creates a file as if dwCreationDisposition is CREATE_NEW.
			/// </summary>
			OpenAlways = 4,
			/// <summary>
			/// Opens a file and truncates it so that its size is 0 (zero) bytes. The function fails if the file does not exist.
			/// The calling process must open the file with the GENERIC_WRITE access right.
			/// </summary>
			TruncateExisting = 5
		}

		[Flags]
		public enum EFileAttributes : uint
		{
			Readonly = 0x00000001,
			Hidden = 0x00000002,
			System = 0x00000004,
			Directory = 0x00000010,
			Archive = 0x00000020,
			Device = 0x00000040,
			Normal = 0x00000080,
			Temporary = 0x00000100,
			SparseFile = 0x00000200,
			ReparsePoint = 0x00000400,
			Compressed = 0x00000800,
			Offline = 0x00001000,
			NotContentIndexed = 0x00002000,
			Encrypted = 0x00004000,
			Write_Through = 0x80000000,
			Overlapped = 0x40000000,
			NoBuffering = 0x20000000,
			RandomAccess = 0x10000000,
			SequentialScan = 0x08000000,
			DeleteOnClose = 0x04000000,
			BackupSemantics = 0x02000000,
			PosixSemantics = 0x01000000,
			OpenReparsePoint = 0x00200000,
			OpenNoRecall = 0x00100000,
			FirstPipeInstance = 0x00080000
		}


		[Flags]
		public enum FileMapProtection : uint
		{
			PageNone = 0x00,
			PageReadonly = 0x02,
			PageReadWrite = 0x04,
			PageWriteCopy = 0x08,
			PageExecuteRead = 0x20,
			PageExecuteReadWrite = 0x40,
			SectionCommit = 0x8000000,
			SectionImage = 0x1000000,
			SectionNoCache = 0x10000000,
			SectionReserve = 0x4000000,
		}


		//************************************************************
		// Guid structure
		//************************************************************

		// GUID structure
		//[StructLayout(LayoutKind.Sequential)]
		//public struct Guid
		//{
		//	public int Data1;
		//	public System.UInt16 Data2;
		//	public System.UInt16 Data3;
		//	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		//	public byte[] data4;
		//}

		//************************************************************
		// Device Interface
		//************************************************************

		[StructLayout(LayoutKind.Sequential)]
		public struct DeviceInterfaceData
		{
			public UInt32 Size;
			public Guid ClassGuid;
			public UInt32 DevInst;
			public IntPtr Reserved;
		}

		// Device interface detail data
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct DeviceInterfaceDetailData
		{
			public UInt32 Size;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = DIDD_BUFFER_SIZE)]
			public string DevicePath;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct SP_DEVINFO_DATA
		{
			public UInt32 cbSize;
			public Guid ClassGuid;
			public UInt32 DevInst;
			public IntPtr Reserved;
		}

		/// <summary>
		/// Used when registering a window to receive messages about devices added or removed from the system.
		/// </summary>
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
		public class DeviceBroadcastInterface
		{
			public int Size;
			public int DeviceType;
			public int Reserved;
			public Guid ClassGuid;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string Name;
		}

		//************************************************************
		// HIDD Attributes
		//************************************************************

		// HIDD_ATTRIBUTES
		[StructLayout(LayoutKind.Sequential)]
		public struct HIDD_ATTRIBUTES
		{
			public int Size; // = sizeof (struct _HIDD_ATTRIBUTES) = 10

			//
			// Vendor ids of this hid device
			//

			public System.UInt16 VendorID;
			public System.UInt16 ProductID;
			public System.UInt16 VersionNumber;

			//
			// Additional fields will be added to the end of this structure.
			//
		}

		// HIDP_CAPS
		[StructLayout(LayoutKind.Sequential)]
		public struct HIDP_CAPS
		{
			public System.UInt16 Usage;                 // USHORT
			public System.UInt16 UsagePage;             // USHORT
			public System.UInt16 InputReportByteLength;
			public System.UInt16 OutputReportByteLength;
			public System.UInt16 FeatureReportByteLength;
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
			public System.UInt16[] Reserved;                // USHORT  Reserved[17];			
			public System.UInt16 NumberLinkCollectionNodes;
			public System.UInt16 NumberInputButtonCaps;
			public System.UInt16 NumberInputValueCaps;
			public System.UInt16 NumberInputDataIndices;
			public System.UInt16 NumberOutputButtonCaps;
			public System.UInt16 NumberOutputValueCaps;
			public System.UInt16 NumberOutputDataIndices;
			public System.UInt16 NumberFeatureButtonCaps;
			public System.UInt16 NumberFeatureValueCaps;
			public System.UInt16 NumberFeatureDataIndices;
		}

		//HIDP_REPORT_TYPE 
		public enum HIDP_REPORT_TYPE
		{
			HidP_Input,     // 0 input
			HidP_Output,    // 1 output
			HidP_Feature    // 2 feature
		}

		// Structures in the union belonging to HIDP_VALUE_CAPS (see below)

		// Range
		[StructLayout(LayoutKind.Sequential)]
		public struct Range
		{
			public System.UInt16 UsageMin;          // USAGE	UsageMin; // USAGE  Usage; 
			public System.UInt16 UsageMax;          // USAGE	UsageMax; // USAGE	Reserved1;
			public System.UInt16 StringMin;         // USHORT  StringMin; // StringIndex; 
			public System.UInt16 StringMax;         // USHORT	StringMax;// Reserved2;
			public System.UInt16 DesignatorMin;     // USHORT  DesignatorMin; // DesignatorIndex; 
			public System.UInt16 DesignatorMax;     // USHORT	DesignatorMax; //Reserved3; 
			public System.UInt16 DataIndexMin;      // USHORT  DataIndexMin;  // DataIndex; 
			public System.UInt16 DataIndexMax;      // USHORT	DataIndexMax; // Reserved4;
		}

		// Range
		[StructLayout(LayoutKind.Sequential)]
		public struct NotRange
		{
			public System.UInt16 Usage;
			public System.UInt16 Reserved1;
			public System.UInt16 StringIndex;
			public System.UInt16 Reserved2;
			public System.UInt16 DesignatorIndex;
			public System.UInt16 Reserved3;
			public System.UInt16 DataIndex;
			public System.UInt16 Reserved4;
		}

		//HIDP_VALUE_CAPS
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Ansi)]
		public struct HIDP_VALUE_CAPS
		{
			//
			[FieldOffset(0)] public System.UInt16 UsagePage;                    // USHORT
			[FieldOffset(2)] public System.Byte ReportID;                       // UCHAR  ReportID;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(3)] public System.Boolean IsAlias;                     // BOOLEAN  IsAlias;
			[FieldOffset(4)] public System.UInt16 BitField;                     // USHORT  BitField;
			[FieldOffset(6)] public System.UInt16 LinkCollection;               //USHORT  LinkCollection;
			[FieldOffset(8)] public System.UInt16 LinkUsage;                    // USAGE  LinkUsage;
			[FieldOffset(10)] public System.UInt16 LinkUsagePage;               // USAGE  LinkUsagePage;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(12)] public System.Boolean IsRange;                    // BOOLEAN  IsRange;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(13)] public System.Boolean IsStringRange;              // BOOLEAN  IsStringRange;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(14)] public System.Boolean IsDesignatorRange;          // BOOLEAN  IsDesignatorRange;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(15)] public System.Boolean IsAbsolute;                 // BOOLEAN  IsAbsolute;
			[MarshalAs(UnmanagedType.I1)]
			[FieldOffset(16)] public System.Boolean HasNull;                    // BOOLEAN  HasNull;
			[FieldOffset(17)] public System.Char Reserved;                      // UCHAR  Reserved;
			[FieldOffset(18)] public System.UInt16 BitSize;                     // USHORT  BitSize;
			[FieldOffset(20)] public System.UInt16 ReportCount;                 // USHORT  ReportCount;
			[FieldOffset(22)] public System.UInt16 Reserved2a;                  // USHORT  Reserved2[5];		
			[FieldOffset(24)] public System.UInt16 Reserved2b;                  // USHORT  Reserved2[5];
			[FieldOffset(26)] public System.UInt16 Reserved2c;                  // USHORT  Reserved2[5];
			[FieldOffset(28)] public System.UInt16 Reserved2d;                  // USHORT  Reserved2[5];
			[FieldOffset(30)] public System.UInt16 Reserved2e;                  // USHORT  Reserved2[5];
			[FieldOffset(32)] public System.UInt16 UnitsExp;                    // ULONG  UnitsExp;
			[FieldOffset(34)] public System.UInt16 Units;                       // ULONG  Units;
			[FieldOffset(36)] public System.Int16 LogicalMin;                   // LONG  LogicalMin;   ;
			[FieldOffset(38)] public System.Int16 LogicalMax;                   // LONG  LogicalMax
			[FieldOffset(40)] public System.Int16 PhysicalMin;                  // LONG  PhysicalMin, 
			[FieldOffset(42)] public System.Int16 PhysicalMax;                  // LONG  PhysicalMax;
																				// The Structs in the Union			
			[FieldOffset(44)] public Range Range;
			[FieldOffset(44)] public Range NotRange;
		}

		// API declarations relating to file I/O.

		// ******************************************************************************
		// API constants
		// ******************************************************************************


		public const uint FILE_FLAG_OVERLAPPED = 0x40000000;
		public const int WAIT_TIMEOUT = 0x102;
		public const short WAIT_OBJECT_0 = 0;

		// ******************************************************************************
		// Structures and classes for API calls, listed alphabetically
		// ******************************************************************************

		[StructLayout(LayoutKind.Sequential)]
		public struct OVERLAPPED
		{
			public int Internal;
			public int InternalHigh;
			public int Offset;
			public int OffsetHigh;
			public int hEvent;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct SECURITY_ATTRIBUTES
		{
			public int nLength;
			public int lpSecurityDescriptor;
			public int bInheritHandle;
		}

		#endregion

		// ----------------------------------------------------------------------------------
		//
		//
		//
		// 
		// Define istances of the structures
		//
		//


        #region DLL Calls
        // ******************************************************************************
        // DLL Calls
        // ******************************************************************************

        // ******************************************************************************
        // DLL Calls - hid.dll
        // ******************************************************************************
        //Get GUID for the HID Class
        [DllImport("hid.dll", SetLastError = true)]
		protected static extern void HidD_GetHidGuid(
			out Guid lpHidGuid);

		[DllImport("hid.dll", SetLastError = true)]
		protected static extern bool HidD_GetAttributes(
			SafeFileHandle hObject,                             // IN HANDLE  HidDeviceObject,
			ref HIDD_ATTRIBUTES Attributes);            // OUT PHIDD_ATTRIBUTES  Attributes

		[DllImport("hid.dll", SetLastError = true)]
		protected static extern bool HidD_GetPreparsedData(
			SafeFileHandle hObject,                             // IN HANDLE  HidDeviceObject,
			ref IntPtr pPHIDP_PREPARSED_DATA);             // OUT PHIDP_PREPARSED_DATA  *PreparsedData

		[DllImport("hid.dll", SetLastError = true)]
		protected static extern int HidP_GetCaps(
			IntPtr pPHIDP_PREPARSED_DATA,                   // IN PHIDP_PREPARSED_DATA  PreparsedData,
			out HIDP_CAPS myPHIDP_CAPS);                // OUT PHIDP_CAPS  Capabilities

		[DllImport("hid.dll")]
		protected static extern bool HidD_SetOutputReport(
			IntPtr HidDeviceObject,
			byte[] lpReportBuffer,
			int ReportBufferLength);

		[DllImport("hid.dll", SetLastError = true)]
		protected static extern int HidP_GetValueCaps(
			HIDP_REPORT_TYPE ReportType,                                // IN HIDP_REPORT_TYPE  ReportType,
			[In, Out] HIDP_VALUE_CAPS[] ValueCaps,                      // OUT PHIDP_VALUE_CAPS  ValueCaps,
			ref int ValueCapsLength,                                    // IN OUT PULONG  ValueCapsLength,
			IntPtr pPHIDP_PREPARSED_DATA);                                  // IN PHIDP_PREPARSED_DATA  PreparsedData

		// 13
		[DllImport("hid.dll", SetLastError = true)]
		protected static extern bool HidD_FreePreparsedData(
			IntPtr pPHIDP_PREPARSED_DATA            // IN PHIDP_PREPARSED_DATA  PreparsedData
			);

		[DllImport("hid.dll")]
		protected static extern bool HidD_GetProductString(
			IntPtr HidDeviceObject,
			IntPtr Buffer,
			uint BufferLength);

		[DllImport("hid.dll")]
		protected static extern bool HidD_GetSerialNumberString(
			SafeFileHandle HidDeviceObject,
			StringBuilder Buffer,
			uint BufferLength);

		[DllImport("hid.dll")]
		protected static extern bool HidD_GetManufacturerString(
			SafeFileHandle HidDeviceObject,
			StringBuilder Buffer,
			Int32 BufferLength);

		// ******************************************************************************
		// DLL Calls - setupapi.dll
		// ******************************************************************************

		//Get array of structures with the HID info
		[DllImport("setupapi.dll", CharSet = CharSet.Auto)]
		protected static extern IntPtr SetupDiGetClassDevs(
			ref Guid lpHidGuid,
			IntPtr Enumerator,
			IntPtr hwndParent,
			Int32 Flags);

		//Get context structure for a device interface element
		//
		//  SetupDiEnumDeviceInterfaces returns a context structure for a device 
		//  interface element of a device information set. Each call returns information 
		//  about one device interface; the function can be called repeatedly to get information 
		//  about several interfaces exposed by one or more devices.
		//
		[DllImport(@"setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		protected static extern bool SetupDiEnumDeviceInterfaces(
			IntPtr DeviceInfoSet,
			ref SP_DEVINFO_DATA DeviceInfoData,
			ref Guid lpHidGuid,
			uint MemberIndex,
			ref DeviceInterfaceData lpDeviceInterfaceData);

		[DllImport(@"setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		protected static extern bool SetupDiEnumDeviceInterfaces(
			IntPtr DeviceInfoSet,
			IntPtr DeviceInfoData,
			ref Guid lpHidGuid,
			uint MemberIndex,
			ref DeviceInterfaceData lpDeviceInterfaceData);

		//	Get device Path name
		//  Works for the first pass  --> to get the required size

		[DllImport(@"setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		protected static extern bool SetupDiGetDeviceInterfaceDetail(
			IntPtr DeviceInfoSet,
			ref DeviceInterfaceData lpDeviceInterfaceData,
			IntPtr aPtr,
			uint detailSize,
			ref uint requiredSize,
			IntPtr bPtr);

		[DllImport(@"setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
		protected static extern bool SetupDiGetDeviceInterfaceDetail(
			IntPtr DeviceInfoSet,
			ref DeviceInterfaceData lpDeviceInterfaceData,
			ref DeviceInterfaceDetailData lpDeviceInterDetail,
			uint detailSize,
			ref uint requiredSize,
			IntPtr bPtr);

		[DllImport("setupapi.dll", SetLastError = true)]
		protected static extern bool SetupDiDestroyDeviceInfoList(
			IntPtr DeviceInfoSet                // IN HDEVINFO  DeviceInfoSet
			);

		// ******************************************************************************
		// DLL Calls - kernel32.dll
		// ******************************************************************************

		[DllImport("kernel32.dll", SetLastError = true)]
		protected static extern uint GetLastError();

		[DllImport("kernel32.dll", SetLastError = true)]
		protected static extern bool CancelIo(
			IntPtr hFile);

		[DllImport("kernel32.dll", SetLastError = true)]
		protected static extern bool CloseHandle(
			IntPtr hObject);

		[DllImport("kernel32.dll", SetLastError = true)]
		protected static extern IntPtr CreateEvent(
			ref SECURITY_ATTRIBUTES SecurityAttributes,
			bool bManualReset,
			bool bInitialState,
			string lpName);

		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
		public static extern SafeFileHandle CreateFile(
		   string lpFileName,
		   EFileAccess dwDesiredAccess,
		   EFileShare dwShareMode,
		   IntPtr lpSecurityAttributes,
		   ECreationDisposition dwCreationDisposition,
		   EFileAttributes dwFlagsAndAttributes,
		   IntPtr hTemplateFile);

		[DllImport("kernel32.dll", SetLastError = true)]
		protected static extern bool ReadFile(
			IntPtr hFile,
			out byte[] lpBuffer,
			uint nNumberOfBytesToRead,
			out uint lpNumberOfBytesRead,
			IntPtr lpOverlapped);

		[DllImport("kernel32.dll")]
		protected static extern uint WaitForSingleObject(
			IntPtr hHandle,
			uint dwMilliseconds);

		[DllImport("kernel32.dll")]
		protected static extern bool WriteFile(
			IntPtr hFile,
			byte[] lpBuffer,
			uint nNumberOfBytesToWrite,
			out uint lpNumberOfBytesWritten,
			ref NativeOverlapped lpOverlapped);

		// ******************************************************************************
		// DLL Calls - user32.dll
		// ******************************************************************************

		[DllImport("user32.dll", SetLastError = true)] 
		protected static extern IntPtr RegisterDeviceNotification(
			IntPtr hwnd,
			DeviceBroadcastInterface oInterface,
			uint nFlags);

		[DllImport("user32.dll", SetLastError = true)] 
		protected static extern bool UnregisterDeviceNotification(
			IntPtr hHandle);

		protected static IntPtr InvalidHandleValue = new IntPtr(-1);

		public static Guid HIDGuid
		{
			get
			{
				Guid gHid = new Guid();
				HidD_GetHidGuid(out gHid);
				return gHid;
				//return new Guid("A5DCBF10-6530-11D2-901F-00C04FB951ED"); //gHid;
			}
		}

		/// <summary>
		/// Registers a window to receive windows messages when a device is inserted/removed. Need to call this
		/// from a form when its handle has been created, not in the form constructor. Use form's OnHandleCreated override.
		/// </summary>
		/// <param name="hWnd">Handle to window that will receive messages</param>
		/// <param name="gClass">Class of devices to get messages for</param>
		/// <returns>A handle used when unregistering</returns>
		public static IntPtr RegisterForUsbEvents(IntPtr hWnd, Guid gClass)
		{
			DeviceBroadcastInterface oInterfaceIn = new DeviceBroadcastInterface();
			oInterfaceIn.Size = Marshal.SizeOf(oInterfaceIn);
			oInterfaceIn.ClassGuid = gClass;
			oInterfaceIn.DeviceType = DEVTYP_DEVICEINTERFACE;
			oInterfaceIn.Reserved = 0;
			return RegisterDeviceNotification(hWnd, oInterfaceIn, DEVICE_NOTIFY_WINDOW_HANDLE);
		}
		/// <summary>
		/// Unregisters notifications. Can be used in form dispose
		/// </summary>
		/// <param name="hHandle">Handle returned from RegisterForUSBEvents</param>
		/// <returns>True if successful</returns>
		public static bool UnregisterForUsbEvents(IntPtr hHandle)
		{
			return UnregisterDeviceNotification(hHandle);
		}

		#endregion

	}
}
