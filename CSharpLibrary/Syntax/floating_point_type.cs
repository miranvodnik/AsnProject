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
	// class associated with syntax rule floating-point-type
	//

	[DataContract]
	public class	floating_point_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule floating-point-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule floating-point-type
		{
			g_floating_point_type_1 = 1,	// float

			g_floating_point_type_2 = 2,	// double

		};
		#endregion
		#region production markers associated with the syntax rule floating-point-type

		// markers associated with production: floating-point-type -> float

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: floating-point-type -> double

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule floating-point-type

		// Constructor declaration(s) associated with production(s) of syntax rule floating-point-type

		//
		// Constructor associated with the following production(s)
		// floating-point-type -> float

		// floating-point-type -> double

		//

		public floating_point_type (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._floating_point_type_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_floating_point_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_float = p_token;
				break;
			case production_kind.g_floating_point_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_double = p_token;
				break;
			default:
				{
					string[] args = new string[] { "floating_point_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public floating_point_type () { }

		// Copy constructor

		public floating_point_type (floating_point_type p_floating_point_type) : base (p_floating_point_type.id, p_floating_point_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_floating_point_type.appInfo;
			switch ((production_kind) p_floating_point_type.kind)
			{
				case production_kind.g_floating_point_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_float = (p_floating_point_type.m_float != null) ? new SyntaxTreeToken (p_floating_point_type.m_float) : null) != null) m_float.parent = this;
					break;
				case production_kind.g_floating_point_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_double = (p_floating_point_type.m_double != null) ? new SyntaxTreeToken (p_floating_point_type.m_double) : null) != null) m_double.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "floating_point_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new floating_point_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_float?.Dispose ();
			m_double?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule floating-point-type

		// Content changing function(s) associated with production(s) of syntax rule floating-point-type

		//
		// Content changing function associated with following production(s)
		// floating-point-type -> float

		// floating-point-type -> double

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_floating_point_type_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_float = p_token;
				break;
			case production_kind.g_floating_point_type_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_double = p_token;
				break;
			default:
				{
					string[] args = new string[] { "floating_point_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule floating-point-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_float != null) && m_float.checkInclusion (element) ||
				(m_double != null) && m_double.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule floating-point-type

		//
		// emit production tree node associated with any production of syntax rule floating-point-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_floating_point_type_1:
					// emit syntax tree node associated with production
					// floating-point-type: float

					s += m_float.Emit (depth - 1);
				break;
				case production_kind.g_floating_point_type_2:
					// emit syntax tree node associated with production
					// floating-point-type: double

					s += m_double.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule floating-point-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "floating_point_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_floating_point_type_1:
					// emit syntax tree node associated with production
					// floating-point-type: float

					s += "float";
				break;
				case production_kind.g_floating_point_type_2:
					// emit syntax tree node associated with production
					// floating-point-type: double

					s += "double";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule floating-point-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule floating-point-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			floating_point_type.production_kind kind = (floating_point_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case floating_point_type.production_kind.g_floating_point_type_1:
					// traverse syntax tree node associated with production
					// floating-point-type: float

						m_float.Visit (visitor, appData);
				break;
				case floating_point_type.production_kind.g_floating_point_type_2:
					// traverse syntax tree node associated with production
					// floating-point-type: double

						m_double.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_float?.reparent (this);
			m_double?.reparent (this);
		}

		//
		// initialize object associated with syntax rule floating-point-type
		//

		public void _init ()
		{
			m_float = null;
			m_double = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule floating-point-type

		// counter of all nodes associated with syntax rule floating-point-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule floating-point-type
		[DataMember (Name = "m_float")] public SyntaxTreeToken m_float { get; private set; }
		[DataMember (Name = "m_double")] public SyntaxTreeToken m_double { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule floating-point-type

		// delegate function (callback) prototype associated with syntax rule floating-point-type
		public delegate bool floating_point_type_Callback (SyntaxTreeCallbackReason reason, floating_point_type.production_kind kind, floating_point_type p_floating_point_type);

		// event associated with syntax rule floating-point-type
		public event floating_point_type_Callback floating_point_type_Event;

		// event trigger associated with syntax rule floating-point-type
		public bool Raise_floating_point_type_Event (SyntaxTreeCallbackReason reason, floating_point_type.production_kind kind, floating_point_type p_floating_point_type)
		{
			bool? status = floating_point_type_Event?.Invoke (reason, kind, p_floating_point_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule floating-point-type
		//
		// traverse syntax tree node associated with any production of syntax rule floating-point-type
		//

		public void Traverse (floating_point_type p_floating_point_type)
		{
			if (p_floating_point_type.isLocked())
				return;
			p_floating_point_type.dolock();
			floating_point_type.production_kind kind = (floating_point_type.production_kind) p_floating_point_type.kind;
			p_floating_point_type.turn_reset ();
			if (Raise_floating_point_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_floating_point_type))
			switch (kind)
			{
				case floating_point_type.production_kind.g_floating_point_type_1:
					// traverse syntax tree node associated with production
					// floating-point-type: float

				break;
				case floating_point_type.production_kind.g_floating_point_type_2:
					// traverse syntax tree node associated with production
					// floating-point-type: double

				break;
			}
			Raise_floating_point_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_floating_point_type);
			p_floating_point_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule floating-point-type
		//

		public void TraverseCommon (floating_point_type p_floating_point_type)
		{
			floating_point_type.production_kind kind = (floating_point_type.production_kind) p_floating_point_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_floating_point_type))
			switch (kind)
			{
				case floating_point_type.production_kind.g_floating_point_type_1:
					// traverse syntax tree node associated with production
					// floating-point-type: float

						TraverseCommon (p_floating_point_type.m_float);
				break;
				case floating_point_type.production_kind.g_floating_point_type_2:
					// traverse syntax tree node associated with production
					// floating-point-type: double

						TraverseCommon (p_floating_point_type.m_double);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_floating_point_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule floating-point-type

		//
		// create syntax tree node associated with production
		// floating-point-type: float

		//

		public floating_point_type floating_point_type_1 (SyntaxTreeToken p_token)
		{
			floating_point_type p_floating_point_type_ref = new floating_point_type(p_token, 1);
			p_token.parent = p_floating_point_type_ref;
			Raise_floating_point_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, floating_point_type.production_kind.g_floating_point_type_1, p_floating_point_type_ref);
			return p_floating_point_type_ref;
		}

		//
		// create syntax tree node associated with production
		// floating-point-type: double

		//

		public floating_point_type floating_point_type_2 (SyntaxTreeToken p_token)
		{
			floating_point_type p_floating_point_type_ref = new floating_point_type(p_token, 2);
			p_token.parent = p_floating_point_type_ref;
			Raise_floating_point_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, floating_point_type.production_kind.g_floating_point_type_2, p_floating_point_type_ref);
			return p_floating_point_type_ref;
		}
		#endregion
	};
}
