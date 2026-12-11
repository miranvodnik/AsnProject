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
	// class associated with syntax rule integral-type
	//

	[DataContract]
	public class	integral_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule integral-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule integral-type
		{
			g_integral_type_1 = 1,	// sbyte

			g_integral_type_2 = 2,	// byte

			g_integral_type_3 = 3,	// short

			g_integral_type_4 = 4,	// ushort

			g_integral_type_5 = 5,	// int

			g_integral_type_6 = 6,	// uint

			g_integral_type_7 = 7,	// long

			g_integral_type_8 = 8,	// ulong

			g_integral_type_9 = 9,	// char

		};
		#endregion
		#region production markers associated with the syntax rule integral-type

		// markers associated with production: integral-type -> sbyte

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> byte

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> short

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> ushort

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> int

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> uint

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> long

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> ulong

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: integral-type -> char

		public enum production_marker_9 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule integral-type

		// Constructor declaration(s) associated with production(s) of syntax rule integral-type

		//
		// Constructor associated with the following production(s)
		// integral-type -> sbyte

		// integral-type -> byte

		// integral-type -> short

		// integral-type -> ushort

		// integral-type -> int

		// integral-type -> uint

		// integral-type -> long

		// integral-type -> ulong

		// integral-type -> char

		//

		public integral_type (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._integral_type_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_integral_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sbyte = p_token;
				break;
			case production_kind.g_integral_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_byte = p_token;
				break;
			case production_kind.g_integral_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_short = p_token;
				break;
			case production_kind.g_integral_type_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ushort = p_token;
				break;
			case production_kind.g_integral_type_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_int = p_token;
				break;
			case production_kind.g_integral_type_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_uint = p_token;
				break;
			case production_kind.g_integral_type_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_long = p_token;
				break;
			case production_kind.g_integral_type_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ulong = p_token;
				break;
			case production_kind.g_integral_type_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_char = p_token;
				break;
			default:
				{
					string[] args = new string[] { "integral_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public integral_type () { }

		// Copy constructor

		public integral_type (integral_type p_integral_type) : base (p_integral_type.id, p_integral_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_integral_type.appInfo;
			switch ((production_kind) p_integral_type.kind)
			{
				case production_kind.g_integral_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sbyte = (p_integral_type.m_sbyte != null) ? new SyntaxTreeToken (p_integral_type.m_sbyte) : null) != null) m_sbyte.parent = this;
					break;
				case production_kind.g_integral_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_byte = (p_integral_type.m_byte != null) ? new SyntaxTreeToken (p_integral_type.m_byte) : null) != null) m_byte.parent = this;
					break;
				case production_kind.g_integral_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_short = (p_integral_type.m_short != null) ? new SyntaxTreeToken (p_integral_type.m_short) : null) != null) m_short.parent = this;
					break;
				case production_kind.g_integral_type_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ushort = (p_integral_type.m_ushort != null) ? new SyntaxTreeToken (p_integral_type.m_ushort) : null) != null) m_ushort.parent = this;
					break;
				case production_kind.g_integral_type_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_int = (p_integral_type.m_int != null) ? new SyntaxTreeToken (p_integral_type.m_int) : null) != null) m_int.parent = this;
					break;
				case production_kind.g_integral_type_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_uint = (p_integral_type.m_uint != null) ? new SyntaxTreeToken (p_integral_type.m_uint) : null) != null) m_uint.parent = this;
					break;
				case production_kind.g_integral_type_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_long = (p_integral_type.m_long != null) ? new SyntaxTreeToken (p_integral_type.m_long) : null) != null) m_long.parent = this;
					break;
				case production_kind.g_integral_type_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ulong = (p_integral_type.m_ulong != null) ? new SyntaxTreeToken (p_integral_type.m_ulong) : null) != null) m_ulong.parent = this;
					break;
				case production_kind.g_integral_type_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_char = (p_integral_type.m_char != null) ? new SyntaxTreeToken (p_integral_type.m_char) : null) != null) m_char.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "integral_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new integral_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_sbyte?.Dispose ();
			m_byte?.Dispose ();
			m_short?.Dispose ();
			m_ushort?.Dispose ();
			m_int?.Dispose ();
			m_uint?.Dispose ();
			m_long?.Dispose ();
			m_ulong?.Dispose ();
			m_char?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule integral-type

		// Content changing function(s) associated with production(s) of syntax rule integral-type

		//
		// Content changing function associated with following production(s)
		// integral-type -> sbyte

		// integral-type -> byte

		// integral-type -> short

		// integral-type -> ushort

		// integral-type -> int

		// integral-type -> uint

		// integral-type -> long

		// integral-type -> ulong

		// integral-type -> char

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_integral_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sbyte = p_token;
				break;
			case production_kind.g_integral_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_byte = p_token;
				break;
			case production_kind.g_integral_type_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_short = p_token;
				break;
			case production_kind.g_integral_type_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ushort = p_token;
				break;
			case production_kind.g_integral_type_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_int = p_token;
				break;
			case production_kind.g_integral_type_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_uint = p_token;
				break;
			case production_kind.g_integral_type_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_long = p_token;
				break;
			case production_kind.g_integral_type_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ulong = p_token;
				break;
			case production_kind.g_integral_type_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_char = p_token;
				break;
			default:
				{
					string[] args = new string[] { "integral_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule integral-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_sbyte != null) && m_sbyte.checkInclusion (element) ||
				(m_byte != null) && m_byte.checkInclusion (element) ||
				(m_short != null) && m_short.checkInclusion (element) ||
				(m_ushort != null) && m_ushort.checkInclusion (element) ||
				(m_int != null) && m_int.checkInclusion (element) ||
				(m_uint != null) && m_uint.checkInclusion (element) ||
				(m_long != null) && m_long.checkInclusion (element) ||
				(m_ulong != null) && m_ulong.checkInclusion (element) ||
				(m_char != null) && m_char.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule integral-type

		//
		// emit production tree node associated with any production of syntax rule integral-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_integral_type_1:
					// emit syntax tree node associated with production
					// integral-type: sbyte

					s += m_sbyte.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_2:
					// emit syntax tree node associated with production
					// integral-type: byte

					s += m_byte.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_3:
					// emit syntax tree node associated with production
					// integral-type: short

					s += m_short.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_4:
					// emit syntax tree node associated with production
					// integral-type: ushort

					s += m_ushort.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_5:
					// emit syntax tree node associated with production
					// integral-type: int

					s += m_int.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_6:
					// emit syntax tree node associated with production
					// integral-type: uint

					s += m_uint.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_7:
					// emit syntax tree node associated with production
					// integral-type: long

					s += m_long.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_8:
					// emit syntax tree node associated with production
					// integral-type: ulong

					s += m_ulong.Emit (depth - 1);
				break;
				case production_kind.g_integral_type_9:
					// emit syntax tree node associated with production
					// integral-type: char

					s += m_char.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule integral-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "integral_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_integral_type_1:
					// emit syntax tree node associated with production
					// integral-type: sbyte

					s += "sbyte";
				break;
				case production_kind.g_integral_type_2:
					// emit syntax tree node associated with production
					// integral-type: byte

					s += "byte";
				break;
				case production_kind.g_integral_type_3:
					// emit syntax tree node associated with production
					// integral-type: short

					s += "short";
				break;
				case production_kind.g_integral_type_4:
					// emit syntax tree node associated with production
					// integral-type: ushort

					s += "ushort";
				break;
				case production_kind.g_integral_type_5:
					// emit syntax tree node associated with production
					// integral-type: int

					s += "int";
				break;
				case production_kind.g_integral_type_6:
					// emit syntax tree node associated with production
					// integral-type: uint

					s += "uint";
				break;
				case production_kind.g_integral_type_7:
					// emit syntax tree node associated with production
					// integral-type: long

					s += "long";
				break;
				case production_kind.g_integral_type_8:
					// emit syntax tree node associated with production
					// integral-type: ulong

					s += "ulong";
				break;
				case production_kind.g_integral_type_9:
					// emit syntax tree node associated with production
					// integral-type: char

					s += "char";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule integral-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule integral-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			integral_type.production_kind kind = (integral_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case integral_type.production_kind.g_integral_type_1:
					// traverse syntax tree node associated with production
					// integral-type: sbyte

						m_sbyte.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_2:
					// traverse syntax tree node associated with production
					// integral-type: byte

						m_byte.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_3:
					// traverse syntax tree node associated with production
					// integral-type: short

						m_short.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_4:
					// traverse syntax tree node associated with production
					// integral-type: ushort

						m_ushort.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_5:
					// traverse syntax tree node associated with production
					// integral-type: int

						m_int.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_6:
					// traverse syntax tree node associated with production
					// integral-type: uint

						m_uint.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_7:
					// traverse syntax tree node associated with production
					// integral-type: long

						m_long.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_8:
					// traverse syntax tree node associated with production
					// integral-type: ulong

						m_ulong.Visit (visitor, appData);
				break;
				case integral_type.production_kind.g_integral_type_9:
					// traverse syntax tree node associated with production
					// integral-type: char

						m_char.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_sbyte?.reparent (this);
			m_byte?.reparent (this);
			m_short?.reparent (this);
			m_ushort?.reparent (this);
			m_int?.reparent (this);
			m_uint?.reparent (this);
			m_long?.reparent (this);
			m_ulong?.reparent (this);
			m_char?.reparent (this);
		}

		//
		// initialize object associated with syntax rule integral-type
		//

		public void _init ()
		{
			m_sbyte = null;
			m_byte = null;
			m_short = null;
			m_ushort = null;
			m_int = null;
			m_uint = null;
			m_long = null;
			m_ulong = null;
			m_char = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule integral-type

		// counter of all nodes associated with syntax rule integral-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule integral-type
		[DataMember (Name = "m_sbyte")] public SyntaxTreeToken m_sbyte { get; private set; }
		[DataMember (Name = "m_byte")] public SyntaxTreeToken m_byte { get; private set; }
		[DataMember (Name = "m_short")] public SyntaxTreeToken m_short { get; private set; }
		[DataMember (Name = "m_ushort")] public SyntaxTreeToken m_ushort { get; private set; }
		[DataMember (Name = "m_int")] public SyntaxTreeToken m_int { get; private set; }
		[DataMember (Name = "m_uint")] public SyntaxTreeToken m_uint { get; private set; }
		[DataMember (Name = "m_long")] public SyntaxTreeToken m_long { get; private set; }
		[DataMember (Name = "m_ulong")] public SyntaxTreeToken m_ulong { get; private set; }
		[DataMember (Name = "m_char")] public SyntaxTreeToken m_char { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule integral-type

		// delegate function (callback) prototype associated with syntax rule integral-type
		public delegate bool integral_type_Callback (SyntaxTreeCallbackReason reason, integral_type.production_kind kind, integral_type p_integral_type);

		// event associated with syntax rule integral-type
		public event integral_type_Callback integral_type_Event;

		// event trigger associated with syntax rule integral-type
		public bool Raise_integral_type_Event (SyntaxTreeCallbackReason reason, integral_type.production_kind kind, integral_type p_integral_type)
		{
			bool? status = integral_type_Event?.Invoke (reason, kind, p_integral_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule integral-type
		//
		// traverse syntax tree node associated with any production of syntax rule integral-type
		//

		public void Traverse (integral_type p_integral_type)
		{
			if (p_integral_type.isLocked())
				return;
			p_integral_type.dolock();
			integral_type.production_kind kind = (integral_type.production_kind) p_integral_type.kind;
			p_integral_type.turn_reset ();
			if (Raise_integral_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_integral_type))
			switch (kind)
			{
				case integral_type.production_kind.g_integral_type_1:
					// traverse syntax tree node associated with production
					// integral-type: sbyte

				break;
				case integral_type.production_kind.g_integral_type_2:
					// traverse syntax tree node associated with production
					// integral-type: byte

				break;
				case integral_type.production_kind.g_integral_type_3:
					// traverse syntax tree node associated with production
					// integral-type: short

				break;
				case integral_type.production_kind.g_integral_type_4:
					// traverse syntax tree node associated with production
					// integral-type: ushort

				break;
				case integral_type.production_kind.g_integral_type_5:
					// traverse syntax tree node associated with production
					// integral-type: int

				break;
				case integral_type.production_kind.g_integral_type_6:
					// traverse syntax tree node associated with production
					// integral-type: uint

				break;
				case integral_type.production_kind.g_integral_type_7:
					// traverse syntax tree node associated with production
					// integral-type: long

				break;
				case integral_type.production_kind.g_integral_type_8:
					// traverse syntax tree node associated with production
					// integral-type: ulong

				break;
				case integral_type.production_kind.g_integral_type_9:
					// traverse syntax tree node associated with production
					// integral-type: char

				break;
			}
			Raise_integral_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_integral_type);
			p_integral_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule integral-type
		//

		public void TraverseCommon (integral_type p_integral_type)
		{
			integral_type.production_kind kind = (integral_type.production_kind) p_integral_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_integral_type))
			switch (kind)
			{
				case integral_type.production_kind.g_integral_type_1:
					// traverse syntax tree node associated with production
					// integral-type: sbyte

						TraverseCommon (p_integral_type.m_sbyte);
				break;
				case integral_type.production_kind.g_integral_type_2:
					// traverse syntax tree node associated with production
					// integral-type: byte

						TraverseCommon (p_integral_type.m_byte);
				break;
				case integral_type.production_kind.g_integral_type_3:
					// traverse syntax tree node associated with production
					// integral-type: short

						TraverseCommon (p_integral_type.m_short);
				break;
				case integral_type.production_kind.g_integral_type_4:
					// traverse syntax tree node associated with production
					// integral-type: ushort

						TraverseCommon (p_integral_type.m_ushort);
				break;
				case integral_type.production_kind.g_integral_type_5:
					// traverse syntax tree node associated with production
					// integral-type: int

						TraverseCommon (p_integral_type.m_int);
				break;
				case integral_type.production_kind.g_integral_type_6:
					// traverse syntax tree node associated with production
					// integral-type: uint

						TraverseCommon (p_integral_type.m_uint);
				break;
				case integral_type.production_kind.g_integral_type_7:
					// traverse syntax tree node associated with production
					// integral-type: long

						TraverseCommon (p_integral_type.m_long);
				break;
				case integral_type.production_kind.g_integral_type_8:
					// traverse syntax tree node associated with production
					// integral-type: ulong

						TraverseCommon (p_integral_type.m_ulong);
				break;
				case integral_type.production_kind.g_integral_type_9:
					// traverse syntax tree node associated with production
					// integral-type: char

						TraverseCommon (p_integral_type.m_char);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_integral_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule integral-type

		//
		// create syntax tree node associated with production
		// integral-type: sbyte

		//

		public integral_type integral_type_1 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 1);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_1, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: byte

		//

		public integral_type integral_type_2 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 2);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_2, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: short

		//

		public integral_type integral_type_3 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 3);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_3, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: ushort

		//

		public integral_type integral_type_4 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 4);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_4, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: int

		//

		public integral_type integral_type_5 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 5);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_5, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: uint

		//

		public integral_type integral_type_6 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 6);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_6, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: long

		//

		public integral_type integral_type_7 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 7);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_7, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: ulong

		//

		public integral_type integral_type_8 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 8);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_8, p_integral_type_ref);
			return p_integral_type_ref;
		}

		//
		// create syntax tree node associated with production
		// integral-type: char

		//

		public integral_type integral_type_9 (SyntaxTreeToken p_token)
		{
			integral_type p_integral_type_ref = new integral_type(p_token, 9);
			p_token.parent = p_integral_type_ref;
			Raise_integral_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, integral_type.production_kind.g_integral_type_9, p_integral_type_ref);
			return p_integral_type_ref;
		}
		#endregion
	};
}
