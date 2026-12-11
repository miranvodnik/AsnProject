//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule predefined-type
	//

	[DataContract]
	public class	predefined_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule predefined-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule predefined-type
		{
			g_predefined_type_1 = 1,	// bool

			g_predefined_type_2 = 2,	// byte

			g_predefined_type_3 = 3,	// char

			g_predefined_type_4 = 4,	// decimal

			g_predefined_type_5 = 5,	// double

			g_predefined_type_6 = 6,	// float

			g_predefined_type_7 = 7,	// int

			g_predefined_type_8 = 8,	// long

			g_predefined_type_9 = 9,	// object

			g_predefined_type_10 = 10,	// sbyte

			g_predefined_type_11 = 11,	// short

			g_predefined_type_12 = 12,	// string

			g_predefined_type_13 = 13,	// uint

			g_predefined_type_14 = 14,	// ulong

			g_predefined_type_15 = 15,	// ushort

		};
		#endregion
		#region production markers associated with the syntax rule predefined-type

		// markers associated with production: predefined-type -> bool

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> byte

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> char

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> decimal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> double

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> float

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> int

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> long

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> object

		public enum production_marker_9 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> sbyte

		public enum production_marker_10 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> short

		public enum production_marker_11 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> string

		public enum production_marker_12 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> uint

		public enum production_marker_13 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> ulong

		public enum production_marker_14 : ushort
		{
			final
		};

		// markers associated with production: predefined-type -> ushort

		public enum production_marker_15 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule predefined-type

		// Constructor declaration(s) associated with production(s) of syntax rule predefined-type

		//
		// Constructor associated with the following production(s)
		// predefined-type -> bool

		// predefined-type -> byte

		// predefined-type -> char

		// predefined-type -> decimal

		// predefined-type -> double

		// predefined-type -> float

		// predefined-type -> int

		// predefined-type -> long

		// predefined-type -> object

		// predefined-type -> sbyte

		// predefined-type -> short

		// predefined-type -> string

		// predefined-type -> uint

		// predefined-type -> ulong

		// predefined-type -> ushort

		//

		public predefined_type (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._predefined_type_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_predefined_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_bool = p_token;
				break;
			case production_kind.g_predefined_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_byte = p_token;
				break;
			case production_kind.g_predefined_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_char = p_token;
				break;
			case production_kind.g_predefined_type_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_decimal = p_token;
				break;
			case production_kind.g_predefined_type_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_double = p_token;
				break;
			case production_kind.g_predefined_type_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_float = p_token;
				break;
			case production_kind.g_predefined_type_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_int = p_token;
				break;
			case production_kind.g_predefined_type_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_long = p_token;
				break;
			case production_kind.g_predefined_type_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_object = p_token;
				break;
			case production_kind.g_predefined_type_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sbyte = p_token;
				break;
			case production_kind.g_predefined_type_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_short = p_token;
				break;
			case production_kind.g_predefined_type_12:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_string = p_token;
				break;
			case production_kind.g_predefined_type_13:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_uint = p_token;
				break;
			case production_kind.g_predefined_type_14:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ulong = p_token;
				break;
			case production_kind.g_predefined_type_15:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ushort = p_token;
				break;
			default:
				{
					string[] args = new string[] { "predefined_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public predefined_type () { }

		// Copy constructor

		public predefined_type (predefined_type p_predefined_type) : base (p_predefined_type.id, p_predefined_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_predefined_type.appInfo;
			switch ((production_kind) p_predefined_type.kind)
			{
				case production_kind.g_predefined_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_bool = (p_predefined_type.m_bool != null) ? new SyntaxTreeToken (p_predefined_type.m_bool) : null) != null) m_bool.parent = this;
					break;
				case production_kind.g_predefined_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_byte = (p_predefined_type.m_byte != null) ? new SyntaxTreeToken (p_predefined_type.m_byte) : null) != null) m_byte.parent = this;
					break;
				case production_kind.g_predefined_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_char = (p_predefined_type.m_char != null) ? new SyntaxTreeToken (p_predefined_type.m_char) : null) != null) m_char.parent = this;
					break;
				case production_kind.g_predefined_type_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_decimal = (p_predefined_type.m_decimal != null) ? new SyntaxTreeToken (p_predefined_type.m_decimal) : null) != null) m_decimal.parent = this;
					break;
				case production_kind.g_predefined_type_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_double = (p_predefined_type.m_double != null) ? new SyntaxTreeToken (p_predefined_type.m_double) : null) != null) m_double.parent = this;
					break;
				case production_kind.g_predefined_type_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_float = (p_predefined_type.m_float != null) ? new SyntaxTreeToken (p_predefined_type.m_float) : null) != null) m_float.parent = this;
					break;
				case production_kind.g_predefined_type_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_int = (p_predefined_type.m_int != null) ? new SyntaxTreeToken (p_predefined_type.m_int) : null) != null) m_int.parent = this;
					break;
				case production_kind.g_predefined_type_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_long = (p_predefined_type.m_long != null) ? new SyntaxTreeToken (p_predefined_type.m_long) : null) != null) m_long.parent = this;
					break;
				case production_kind.g_predefined_type_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object = (p_predefined_type.m_object != null) ? new SyntaxTreeToken (p_predefined_type.m_object) : null) != null) m_object.parent = this;
					break;
				case production_kind.g_predefined_type_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sbyte = (p_predefined_type.m_sbyte != null) ? new SyntaxTreeToken (p_predefined_type.m_sbyte) : null) != null) m_sbyte.parent = this;
					break;
				case production_kind.g_predefined_type_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_short = (p_predefined_type.m_short != null) ? new SyntaxTreeToken (p_predefined_type.m_short) : null) != null) m_short.parent = this;
					break;
				case production_kind.g_predefined_type_12:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_string = (p_predefined_type.m_string != null) ? new SyntaxTreeToken (p_predefined_type.m_string) : null) != null) m_string.parent = this;
					break;
				case production_kind.g_predefined_type_13:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_uint = (p_predefined_type.m_uint != null) ? new SyntaxTreeToken (p_predefined_type.m_uint) : null) != null) m_uint.parent = this;
					break;
				case production_kind.g_predefined_type_14:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ulong = (p_predefined_type.m_ulong != null) ? new SyntaxTreeToken (p_predefined_type.m_ulong) : null) != null) m_ulong.parent = this;
					break;
				case production_kind.g_predefined_type_15:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ushort = (p_predefined_type.m_ushort != null) ? new SyntaxTreeToken (p_predefined_type.m_ushort) : null) != null) m_ushort.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "predefined_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new predefined_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_bool?.Dispose ();
			m_byte?.Dispose ();
			m_char?.Dispose ();
			m_decimal?.Dispose ();
			m_double?.Dispose ();
			m_float?.Dispose ();
			m_int?.Dispose ();
			m_long?.Dispose ();
			m_object?.Dispose ();
			m_sbyte?.Dispose ();
			m_short?.Dispose ();
			m_string?.Dispose ();
			m_uint?.Dispose ();
			m_ulong?.Dispose ();
			m_ushort?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule predefined-type

		// Content changing function(s) associated with production(s) of syntax rule predefined-type

		//
		// Content changing function associated with following production(s)
		// predefined-type -> bool

		// predefined-type -> byte

		// predefined-type -> char

		// predefined-type -> decimal

		// predefined-type -> double

		// predefined-type -> float

		// predefined-type -> int

		// predefined-type -> long

		// predefined-type -> object

		// predefined-type -> sbyte

		// predefined-type -> short

		// predefined-type -> string

		// predefined-type -> uint

		// predefined-type -> ulong

		// predefined-type -> ushort

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_predefined_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_bool = p_token;
				break;
			case production_kind.g_predefined_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_byte = p_token;
				break;
			case production_kind.g_predefined_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_char = p_token;
				break;
			case production_kind.g_predefined_type_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_decimal = p_token;
				break;
			case production_kind.g_predefined_type_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_double = p_token;
				break;
			case production_kind.g_predefined_type_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_float = p_token;
				break;
			case production_kind.g_predefined_type_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_int = p_token;
				break;
			case production_kind.g_predefined_type_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_long = p_token;
				break;
			case production_kind.g_predefined_type_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_object = p_token;
				break;
			case production_kind.g_predefined_type_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sbyte = p_token;
				break;
			case production_kind.g_predefined_type_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_short = p_token;
				break;
			case production_kind.g_predefined_type_12:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_string = p_token;
				break;
			case production_kind.g_predefined_type_13:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_uint = p_token;
				break;
			case production_kind.g_predefined_type_14:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ulong = p_token;
				break;
			case production_kind.g_predefined_type_15:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ushort = p_token;
				break;
			default:
				{
					string[] args = new string[] { "predefined_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule predefined-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_bool != null) && m_bool.checkInclusion (element) ||
				(m_byte != null) && m_byte.checkInclusion (element) ||
				(m_char != null) && m_char.checkInclusion (element) ||
				(m_decimal != null) && m_decimal.checkInclusion (element) ||
				(m_double != null) && m_double.checkInclusion (element) ||
				(m_float != null) && m_float.checkInclusion (element) ||
				(m_int != null) && m_int.checkInclusion (element) ||
				(m_long != null) && m_long.checkInclusion (element) ||
				(m_object != null) && m_object.checkInclusion (element) ||
				(m_sbyte != null) && m_sbyte.checkInclusion (element) ||
				(m_short != null) && m_short.checkInclusion (element) ||
				(m_string != null) && m_string.checkInclusion (element) ||
				(m_uint != null) && m_uint.checkInclusion (element) ||
				(m_ulong != null) && m_ulong.checkInclusion (element) ||
				(m_ushort != null) && m_ushort.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule predefined-type

		//
		// emit production tree node associated with any production of syntax rule predefined-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_predefined_type_1:
					// emit syntax tree node associated with production
					// predefined-type: bool

					s += m_bool.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_2:
					// emit syntax tree node associated with production
					// predefined-type: byte

					s += m_byte.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_3:
					// emit syntax tree node associated with production
					// predefined-type: char

					s += m_char.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_4:
					// emit syntax tree node associated with production
					// predefined-type: decimal

					s += m_decimal.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_5:
					// emit syntax tree node associated with production
					// predefined-type: double

					s += m_double.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_6:
					// emit syntax tree node associated with production
					// predefined-type: float

					s += m_float.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_7:
					// emit syntax tree node associated with production
					// predefined-type: int

					s += m_int.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_8:
					// emit syntax tree node associated with production
					// predefined-type: long

					s += m_long.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_9:
					// emit syntax tree node associated with production
					// predefined-type: object

					s += m_object.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_10:
					// emit syntax tree node associated with production
					// predefined-type: sbyte

					s += m_sbyte.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_11:
					// emit syntax tree node associated with production
					// predefined-type: short

					s += m_short.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_12:
					// emit syntax tree node associated with production
					// predefined-type: string

					s += m_string.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_13:
					// emit syntax tree node associated with production
					// predefined-type: uint

					s += m_uint.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_14:
					// emit syntax tree node associated with production
					// predefined-type: ulong

					s += m_ulong.Emit (depth - 1);
				break;
				case production_kind.g_predefined_type_15:
					// emit syntax tree node associated with production
					// predefined-type: ushort

					s += m_ushort.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule predefined-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "predefined_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_predefined_type_1:
					// emit syntax tree node associated with production
					// predefined-type: bool

					s += "bool";
				break;
				case production_kind.g_predefined_type_2:
					// emit syntax tree node associated with production
					// predefined-type: byte

					s += "byte";
				break;
				case production_kind.g_predefined_type_3:
					// emit syntax tree node associated with production
					// predefined-type: char

					s += "char";
				break;
				case production_kind.g_predefined_type_4:
					// emit syntax tree node associated with production
					// predefined-type: decimal

					s += "decimal";
				break;
				case production_kind.g_predefined_type_5:
					// emit syntax tree node associated with production
					// predefined-type: double

					s += "double";
				break;
				case production_kind.g_predefined_type_6:
					// emit syntax tree node associated with production
					// predefined-type: float

					s += "float";
				break;
				case production_kind.g_predefined_type_7:
					// emit syntax tree node associated with production
					// predefined-type: int

					s += "int";
				break;
				case production_kind.g_predefined_type_8:
					// emit syntax tree node associated with production
					// predefined-type: long

					s += "long";
				break;
				case production_kind.g_predefined_type_9:
					// emit syntax tree node associated with production
					// predefined-type: object

					s += "object";
				break;
				case production_kind.g_predefined_type_10:
					// emit syntax tree node associated with production
					// predefined-type: sbyte

					s += "sbyte";
				break;
				case production_kind.g_predefined_type_11:
					// emit syntax tree node associated with production
					// predefined-type: short

					s += "short";
				break;
				case production_kind.g_predefined_type_12:
					// emit syntax tree node associated with production
					// predefined-type: string

					s += "string";
				break;
				case production_kind.g_predefined_type_13:
					// emit syntax tree node associated with production
					// predefined-type: uint

					s += "uint";
				break;
				case production_kind.g_predefined_type_14:
					// emit syntax tree node associated with production
					// predefined-type: ulong

					s += "ulong";
				break;
				case production_kind.g_predefined_type_15:
					// emit syntax tree node associated with production
					// predefined-type: ushort

					s += "ushort";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule predefined-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule predefined-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			predefined_type.production_kind kind = (predefined_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case predefined_type.production_kind.g_predefined_type_1:
					// traverse syntax tree node associated with production
					// predefined-type: bool

						m_bool.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_2:
					// traverse syntax tree node associated with production
					// predefined-type: byte

						m_byte.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_3:
					// traverse syntax tree node associated with production
					// predefined-type: char

						m_char.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_4:
					// traverse syntax tree node associated with production
					// predefined-type: decimal

						m_decimal.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_5:
					// traverse syntax tree node associated with production
					// predefined-type: double

						m_double.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_6:
					// traverse syntax tree node associated with production
					// predefined-type: float

						m_float.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_7:
					// traverse syntax tree node associated with production
					// predefined-type: int

						m_int.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_8:
					// traverse syntax tree node associated with production
					// predefined-type: long

						m_long.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_9:
					// traverse syntax tree node associated with production
					// predefined-type: object

						m_object.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_10:
					// traverse syntax tree node associated with production
					// predefined-type: sbyte

						m_sbyte.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_11:
					// traverse syntax tree node associated with production
					// predefined-type: short

						m_short.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_12:
					// traverse syntax tree node associated with production
					// predefined-type: string

						m_string.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_13:
					// traverse syntax tree node associated with production
					// predefined-type: uint

						m_uint.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_14:
					// traverse syntax tree node associated with production
					// predefined-type: ulong

						m_ulong.Visit (visitor, appData);
				break;
				case predefined_type.production_kind.g_predefined_type_15:
					// traverse syntax tree node associated with production
					// predefined-type: ushort

						m_ushort.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_bool?.reparent (this);
			m_byte?.reparent (this);
			m_char?.reparent (this);
			m_decimal?.reparent (this);
			m_double?.reparent (this);
			m_float?.reparent (this);
			m_int?.reparent (this);
			m_long?.reparent (this);
			m_object?.reparent (this);
			m_sbyte?.reparent (this);
			m_short?.reparent (this);
			m_string?.reparent (this);
			m_uint?.reparent (this);
			m_ulong?.reparent (this);
			m_ushort?.reparent (this);
		}

		//
		// initialize object associated with syntax rule predefined-type
		//

		public void _init ()
		{
			m_bool = null;
			m_byte = null;
			m_char = null;
			m_decimal = null;
			m_double = null;
			m_float = null;
			m_int = null;
			m_long = null;
			m_object = null;
			m_sbyte = null;
			m_short = null;
			m_string = null;
			m_uint = null;
			m_ulong = null;
			m_ushort = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule predefined-type

		// counter of all nodes associated with syntax rule predefined-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule predefined-type
		[DataMember (Name = "m_bool")] public SyntaxTreeToken m_bool { get; private set; }
		[DataMember (Name = "m_byte")] public SyntaxTreeToken m_byte { get; private set; }
		[DataMember (Name = "m_char")] public SyntaxTreeToken m_char { get; private set; }
		[DataMember (Name = "m_decimal")] public SyntaxTreeToken m_decimal { get; private set; }
		[DataMember (Name = "m_double")] public SyntaxTreeToken m_double { get; private set; }
		[DataMember (Name = "m_float")] public SyntaxTreeToken m_float { get; private set; }
		[DataMember (Name = "m_int")] public SyntaxTreeToken m_int { get; private set; }
		[DataMember (Name = "m_long")] public SyntaxTreeToken m_long { get; private set; }
		[DataMember (Name = "m_object")] public SyntaxTreeToken m_object { get; private set; }
		[DataMember (Name = "m_sbyte")] public SyntaxTreeToken m_sbyte { get; private set; }
		[DataMember (Name = "m_short")] public SyntaxTreeToken m_short { get; private set; }
		[DataMember (Name = "m_string")] public SyntaxTreeToken m_string { get; private set; }
		[DataMember (Name = "m_uint")] public SyntaxTreeToken m_uint { get; private set; }
		[DataMember (Name = "m_ulong")] public SyntaxTreeToken m_ulong { get; private set; }
		[DataMember (Name = "m_ushort")] public SyntaxTreeToken m_ushort { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule predefined-type

		// delegate function (callback) prototype associated with syntax rule predefined-type
		public delegate bool predefined_type_Callback (SyntaxTreeCallbackReason reason, predefined_type.production_kind kind, predefined_type p_predefined_type);

		// event associated with syntax rule predefined-type
		public event predefined_type_Callback predefined_type_Event;

		// event trigger associated with syntax rule predefined-type
		public bool Raise_predefined_type_Event (SyntaxTreeCallbackReason reason, predefined_type.production_kind kind, predefined_type p_predefined_type)
		{
			bool? status = predefined_type_Event?.Invoke (reason, kind, p_predefined_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule predefined-type
		//
		// traverse syntax tree node associated with any production of syntax rule predefined-type
		//

		public void Traverse (predefined_type p_predefined_type)
		{
			if (p_predefined_type.isLocked())
				return;
			p_predefined_type.dolock();
			predefined_type.production_kind kind = (predefined_type.production_kind) p_predefined_type.kind;
			p_predefined_type.turn_reset ();
			if (Raise_predefined_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_predefined_type))
			switch (kind)
			{
				case predefined_type.production_kind.g_predefined_type_1:
					// traverse syntax tree node associated with production
					// predefined-type: bool

				break;
				case predefined_type.production_kind.g_predefined_type_2:
					// traverse syntax tree node associated with production
					// predefined-type: byte

				break;
				case predefined_type.production_kind.g_predefined_type_3:
					// traverse syntax tree node associated with production
					// predefined-type: char

				break;
				case predefined_type.production_kind.g_predefined_type_4:
					// traverse syntax tree node associated with production
					// predefined-type: decimal

				break;
				case predefined_type.production_kind.g_predefined_type_5:
					// traverse syntax tree node associated with production
					// predefined-type: double

				break;
				case predefined_type.production_kind.g_predefined_type_6:
					// traverse syntax tree node associated with production
					// predefined-type: float

				break;
				case predefined_type.production_kind.g_predefined_type_7:
					// traverse syntax tree node associated with production
					// predefined-type: int

				break;
				case predefined_type.production_kind.g_predefined_type_8:
					// traverse syntax tree node associated with production
					// predefined-type: long

				break;
				case predefined_type.production_kind.g_predefined_type_9:
					// traverse syntax tree node associated with production
					// predefined-type: object

				break;
				case predefined_type.production_kind.g_predefined_type_10:
					// traverse syntax tree node associated with production
					// predefined-type: sbyte

				break;
				case predefined_type.production_kind.g_predefined_type_11:
					// traverse syntax tree node associated with production
					// predefined-type: short

				break;
				case predefined_type.production_kind.g_predefined_type_12:
					// traverse syntax tree node associated with production
					// predefined-type: string

				break;
				case predefined_type.production_kind.g_predefined_type_13:
					// traverse syntax tree node associated with production
					// predefined-type: uint

				break;
				case predefined_type.production_kind.g_predefined_type_14:
					// traverse syntax tree node associated with production
					// predefined-type: ulong

				break;
				case predefined_type.production_kind.g_predefined_type_15:
					// traverse syntax tree node associated with production
					// predefined-type: ushort

				break;
			}
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_predefined_type);
			p_predefined_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule predefined-type
		//

		public void TraverseCommon (predefined_type p_predefined_type)
		{
			predefined_type.production_kind kind = (predefined_type.production_kind) p_predefined_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_predefined_type))
			switch (kind)
			{
				case predefined_type.production_kind.g_predefined_type_1:
					// traverse syntax tree node associated with production
					// predefined-type: bool

						TraverseCommon (p_predefined_type.m_bool);
				break;
				case predefined_type.production_kind.g_predefined_type_2:
					// traverse syntax tree node associated with production
					// predefined-type: byte

						TraverseCommon (p_predefined_type.m_byte);
				break;
				case predefined_type.production_kind.g_predefined_type_3:
					// traverse syntax tree node associated with production
					// predefined-type: char

						TraverseCommon (p_predefined_type.m_char);
				break;
				case predefined_type.production_kind.g_predefined_type_4:
					// traverse syntax tree node associated with production
					// predefined-type: decimal

						TraverseCommon (p_predefined_type.m_decimal);
				break;
				case predefined_type.production_kind.g_predefined_type_5:
					// traverse syntax tree node associated with production
					// predefined-type: double

						TraverseCommon (p_predefined_type.m_double);
				break;
				case predefined_type.production_kind.g_predefined_type_6:
					// traverse syntax tree node associated with production
					// predefined-type: float

						TraverseCommon (p_predefined_type.m_float);
				break;
				case predefined_type.production_kind.g_predefined_type_7:
					// traverse syntax tree node associated with production
					// predefined-type: int

						TraverseCommon (p_predefined_type.m_int);
				break;
				case predefined_type.production_kind.g_predefined_type_8:
					// traverse syntax tree node associated with production
					// predefined-type: long

						TraverseCommon (p_predefined_type.m_long);
				break;
				case predefined_type.production_kind.g_predefined_type_9:
					// traverse syntax tree node associated with production
					// predefined-type: object

						TraverseCommon (p_predefined_type.m_object);
				break;
				case predefined_type.production_kind.g_predefined_type_10:
					// traverse syntax tree node associated with production
					// predefined-type: sbyte

						TraverseCommon (p_predefined_type.m_sbyte);
				break;
				case predefined_type.production_kind.g_predefined_type_11:
					// traverse syntax tree node associated with production
					// predefined-type: short

						TraverseCommon (p_predefined_type.m_short);
				break;
				case predefined_type.production_kind.g_predefined_type_12:
					// traverse syntax tree node associated with production
					// predefined-type: string

						TraverseCommon (p_predefined_type.m_string);
				break;
				case predefined_type.production_kind.g_predefined_type_13:
					// traverse syntax tree node associated with production
					// predefined-type: uint

						TraverseCommon (p_predefined_type.m_uint);
				break;
				case predefined_type.production_kind.g_predefined_type_14:
					// traverse syntax tree node associated with production
					// predefined-type: ulong

						TraverseCommon (p_predefined_type.m_ulong);
				break;
				case predefined_type.production_kind.g_predefined_type_15:
					// traverse syntax tree node associated with production
					// predefined-type: ushort

						TraverseCommon (p_predefined_type.m_ushort);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_predefined_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule predefined-type

		//
		// create syntax tree node associated with production
		// predefined-type: bool

		//

		public predefined_type predefined_type_1 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 1);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_1, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: byte

		//

		public predefined_type predefined_type_2 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 2);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_2, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: char

		//

		public predefined_type predefined_type_3 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 3);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_3, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: decimal

		//

		public predefined_type predefined_type_4 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 4);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_4, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: double

		//

		public predefined_type predefined_type_5 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 5);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_5, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: float

		//

		public predefined_type predefined_type_6 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 6);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_6, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: int

		//

		public predefined_type predefined_type_7 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 7);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_7, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: long

		//

		public predefined_type predefined_type_8 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 8);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_8, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: object

		//

		public predefined_type predefined_type_9 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 9);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_9, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: sbyte

		//

		public predefined_type predefined_type_10 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 10);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_10, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: short

		//

		public predefined_type predefined_type_11 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 11);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_11, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: string

		//

		public predefined_type predefined_type_12 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 12);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_12, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: uint

		//

		public predefined_type predefined_type_13 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 13);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_13, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: ulong

		//

		public predefined_type predefined_type_14 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 14);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_14, p_predefined_type_ref);
			return p_predefined_type_ref;
		}

		//
		// create syntax tree node associated with production
		// predefined-type: ushort

		//

		public predefined_type predefined_type_15 (SyntaxTreeToken p_token)
		{
			predefined_type p_predefined_type_ref = new predefined_type(p_token, 15);
			p_token.parent = p_predefined_type_ref;
			Raise_predefined_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, predefined_type.production_kind.g_predefined_type_15, p_predefined_type_ref);
			return p_predefined_type_ref;
		}
		#endregion
	};
}
