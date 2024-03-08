using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads;
using log4net;
using log4net.Config;

namespace CMSTestConsoleApp.PLC
{
    public class PLCHelper
    {
        private static ILog _log = LogManager.GetLogger(typeof(PLCHelper));

        public static Type ConvertAdsType(TcAdsSymbolInfo symbol)
        {
            // Arrays and structures
            if (symbol.SubSymbols.Count != 0)
            {
                switch (symbol.Datatype)
                {
                    case AdsDatatypeId.ADST_BIGTYPE:
                        if (symbol.Type.EndsWith("DATE"))
                        {
                            return typeof(DateTime[]); // Array of time stamps
                        }
                        else if (symbol.Type.EndsWith("TIME"))
                        {
                            return typeof(TimeSpan[]); // Array of time spans
                        }
                        else if (symbol.Type.StartsWith("ARRAY"))
                        {
                            return typeof(object[]); // Array of structures
                        }
                        else
                        {
                            return typeof(object); // Structure
                        }
                    case AdsDatatypeId.ADST_BIT:
                        return typeof(bool[]);
                    case AdsDatatypeId.ADST_INT16:
                        return typeof(short[]);
                    case AdsDatatypeId.ADST_INT32:
                        return typeof(int[]);
                    case AdsDatatypeId.ADST_INT64:
                        return typeof(long[]);
                    case AdsDatatypeId.ADST_INT8:
                        return typeof(sbyte[]);
                    case AdsDatatypeId.ADST_MAXTYPES:
                        _log.WarnFormat("Symbol of type 'ADST_MAXTYPES' in array: {0}", symbol.Name);
                        return null; // Unknown ADS type!
                    case AdsDatatypeId.ADST_REAL32:
                        return typeof(float[]);
                    case AdsDatatypeId.ADST_REAL64:
                        return typeof(double[]);
                    case AdsDatatypeId.ADST_REAL80:
                        _log.WarnFormat("Symbol of type 'ADST_REAL80' in array: {0}", symbol.Name);
                        return null; // ADS type not supported in .NET!
                    case AdsDatatypeId.ADST_STRING:
                        return typeof(string[]);
                    case AdsDatatypeId.ADST_UINT16:
                        return typeof(ushort[]);
                    case AdsDatatypeId.ADST_UINT32:
                        return typeof(uint[]);
                    case AdsDatatypeId.ADST_UINT64:
                        return typeof(ulong[]);
                    case AdsDatatypeId.ADST_UINT8:
                        return typeof(byte[]);
                    case AdsDatatypeId.ADST_VOID:
                        _log.WarnFormat("Symbol of type 'ADST_VOID' in array: {0}", symbol.Name);
                        return null; // Null pointer?!
                    case AdsDatatypeId.ADST_WSTRING:
                        return typeof(string[]);
                }
            }
            // Symbols without sub symbols
            else
            {
                switch (symbol.Datatype)
                {
                    case AdsDatatypeId.ADST_BIGTYPE:
                        if (symbol.Type == "DATE")
                        {
                            return typeof(DateTime); // Time stamp
                        }
                        else if (symbol.Type == "TIME")
                        {
                            return typeof(TimeSpan); // Time span
                        }
                        else if (symbol.Type == "INT")
                        {
                            return typeof(short); // Enum value
                        }
                        else if (symbol.Type.Contains("VAR_IN_OUT"))
                        {
                            return null; // Referenced structure or array
                        }
                        else
                        {
                            return typeof(short); // Unknown ADS type => must be an enum value inside an array
                        }
                    case AdsDatatypeId.ADST_BIT:
                        return typeof(bool);
                    case AdsDatatypeId.ADST_INT16:
                        return typeof(short);
                    case AdsDatatypeId.ADST_INT32:
                        return typeof(int);
                    case AdsDatatypeId.ADST_INT64:
                        return typeof(long);
                    case AdsDatatypeId.ADST_INT8:
                        return typeof(sbyte);
                    case AdsDatatypeId.ADST_MAXTYPES:
                        _log.WarnFormat("Symbol of type 'ADST_MAXTYPES': {0}", symbol.Name);
                        return null; // Unknown ADS type!
                    case AdsDatatypeId.ADST_REAL32:
                        return typeof(float);
                    case AdsDatatypeId.ADST_REAL64:
                        return typeof(double);
                    case AdsDatatypeId.ADST_REAL80:
                        _log.WarnFormat("Symbol of type 'ADST_REAL80': {0}", symbol.Name);
                        return null; // ADS type not supported in .NET!
                    case AdsDatatypeId.ADST_STRING:
                        return typeof(string);
                    case AdsDatatypeId.ADST_UINT16:
                        return typeof(ushort);
                    case AdsDatatypeId.ADST_UINT32:
                        return typeof(uint);
                    case AdsDatatypeId.ADST_UINT64:
                        return typeof(ulong);
                    case AdsDatatypeId.ADST_UINT8:
                        return typeof(byte);
                    case AdsDatatypeId.ADST_VOID:
                        _log.WarnFormat("Symbol of type 'ADST_VOID': {0}", symbol.Name);
                        return null; // Null pointer?!
                    case AdsDatatypeId.ADST_WSTRING:
                        return typeof(string);
                }
            }
            return null;
        }
    }
}
