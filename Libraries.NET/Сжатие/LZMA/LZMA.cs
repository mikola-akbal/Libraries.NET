using System;
using System.IO;
using System.Text;
using SevenZip;




namespace Сжатие
{
	/// <summary>
	/// LZMA
	/// </summary>
	public
	static
	class
	LZMA
	{
		/// <summary>
		/// Сжимает, используя LZMA с параметрами по умолчанию
		/// </summary>
		public
		static
		void
		Сжать
		(
			Stream Входной_Поток,
			Stream Выходной_Поток
		)
		{
			var Encoder = new SevenZip.Compression.LZMA.Encoder();




			// -d{N}:  set dictionary - [0, 29], default: 23 (8MB)
			Int32 Dictionary = 1 << 23;

			// -pb{N}: set number of pos bits - [0, 4], default: 2
			Int32 posStateBits = 2;

			// -lc{N}: set number of literal context bits - [0, 8], default: 3
			Int32 litContextBits = 3;

			// -lp{N}: set number of literal pos bits - [0, 4], default: 0
			Int32 litPosBits = 0;

			Int32 algorithm = 2;

			// -fb{N}: set number of fast bytes - [5, 273], default: 128
			Int32 numFastBytes = 128;

			// -mf{MF_ID}: set Match Finder: [bt2, bt4], default: bt4
			string mf = "bt4"; // lower-case !

			// -eos:   write End Of Stream marker
			bool eos = false;




			CoderPropID[] Properties_Ids =
			{
				CoderPropID.DictionarySize,
				CoderPropID.PosStateBits,
				CoderPropID.LitContextBits,
				CoderPropID.LitPosBits,
				CoderPropID.Algorithm,
				CoderPropID.NumFastBytes,
				CoderPropID.MatchFinder,
				CoderPropID.EndMarker
			};

			object[] Properties =
			{
				(Int32)(Dictionary),
				(Int32)(posStateBits),
				(Int32)(litContextBits),
				(Int32)(litPosBits),
				(Int32)(algorithm),
				(Int32)(numFastBytes),
				mf,
				eos
			};




			Encoder.SetCoderProperties(Properties_Ids, Properties);

			Encoder.WriteCoderProperties(Выходной_Поток);




			Int64 FileSize = Входной_Поток.Length;

			for (int i = 0; i < 8; i++)
			{
				Выходной_Поток.WriteByte((Byte)(FileSize >> (8 * i)));
			}




			Encoder.Code(Входной_Поток, Выходной_Поток, -1, -1, null);
		}




		/// <summary>
		/// Сжимает, используя LZMA с параметрами по умолчанию
		/// </summary>
		/// 
		/// <returns>
		/// Архив LZMA
		/// </returns>
		public
		static
		byte[]
		Сжать(byte[] Массив)
		{
			using
			(
				MemoryStream Входной_Поток  = new MemoryStream(Массив),
							 Выходной_Поток = new MemoryStream()
			)
			{
				Сжать
				(
					Входной_Поток,
					Выходной_Поток
				);




				return
				Выходной_Поток.ToArray();
			}
		}




		/// <summary>
		/// Разжимает архив LZMA
		/// </summary>
		public
		static
		void
		Разжать
		(
			Stream Входной_Поток,
			Stream Выходной_Поток
		)
		{
			var Decoder = new SevenZip.Compression.LZMA.Decoder();




			byte[] Properties = new byte[5];

			if (Входной_Поток.Read(Properties, 0, 5) != 5)
				throw new Exception("input .lzma is too short");

			Decoder.SetDecoderProperties(Properties);




			long OutSize = 0;

			for (int i = 0; i < 8; i++)
			{
				int v = Входной_Поток.ReadByte();
				if (v < 0)
					throw new Exception("Can't Read 1");

				OutSize |= ((long)(byte)v) << (8 * i);
			}

			long CompressedSize = Входной_Поток.Length - Входной_Поток.Position;




			Decoder.Code(Входной_Поток, Выходной_Поток, CompressedSize, OutSize, null);
		}




		/// <summary>
		/// Разжимает архив LZMA
		/// </summary>
		/// 
		/// <returns>
		/// Исходный массив
		/// </returns>
		public
		static
		byte[]
		Разжать(byte[] Архив)
		{
			using
			(
				MemoryStream Входной_Поток  = new MemoryStream(Архив),
							 Выходной_Поток = new MemoryStream()
			)
			{
				Разжать
				(
					Входной_Поток,
					Выходной_Поток
				);




				return
				Выходной_Поток.ToArray();
			}
		}
	}
}
