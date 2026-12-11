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
	// class associated with syntax rule simple-type
	//

	[DataContract]
	public class	simple_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule simple-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule simple-type
		{
			g_simple_type_1 = 1,	// numeric-type

			g_simple_type_2 = 2,	// bool

		};
		#endregion
		#region production markers associated with the syntax rule simple-type

		// markers associated with production: simple-type -> numeric-type

		public enum production_marker_1 : ushort
		{
			m_numeric_type,
			final
		};

		// markers associated with production: simple-type -> bool

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule simple-type

		// Constructor declaration(s) associated with production(s) of syntax rule simple-type

		//
		// Constructor associated with the following production(s)
		// simple-type -> numeric-type

		//

		public simple_type (numeric_type p_numeric_type) : base ((uint) ProductionID._simple_type_ID, (uint) production_kind.g_simple_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_numeric_type = p_numeric_type;
		}

		//
		// Constructor associated with the following production(s)
		// simple-type -> bool

		//

		public simple_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._simple_type_ID, (uint) production_kind.g_simple_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_bool = p_token;
		}

		public simple_type () { }

		// Copy constructor

		public simple_type (simple_type p_simple_type) : base (p_simple_type.id, p_simple_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_simple_type.appInfo;
			switch ((production_kind) p_simple_type.kind)
			{
				case production_kind.g_simple_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_numeric_type = (p_simple_type.m_numeric_type != null) ? new numeric_type (p_simple_type.m_numeric_type) : null) != null) m_numeric_type.parent = this;
					break;
				case production_kind.g_simple_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_bool = (p_simple_type.m_bool != null) ? new SyntaxTreeToken (p_simple_type.m_bool) : null) != null) m_bool.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "simple_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new simple_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_numeric_type?.Dispose ();
			m_bool?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule simple-type

		// Content changing function(s) associated with production(s) of syntax rule simple-type

		//
		// Content changing function associated with following production(s)
		// simple-type -> numeric-type

		//

		public void change(numeric_type p_numeric_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_numeric_type = p_numeric_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// simple-type -> bool

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_bool = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule simple-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_numeric_type != null) && m_numeric_type.checkInclusion (element) ||
				(m_bool != null) && m_bool.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule simple-type

		//
		// emit production tree node associated with any production of syntax rule simple-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_simple_type_1:
					// emit syntax tree node associated with production
					// simple-type: numeric-type

					s += m_numeric_type.Emit (depth - 1);
				break;
				case production_kind.g_simple_type_2:
					// emit syntax tree node associated with production
					// simple-type: bool

					s += m_bool.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule simple-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "simple_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_simple_type_1:
					// emit syntax tree node associated with production
					// simple-type: numeric-type

					s += m_numeric_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_simple_type_2:
					// emit syntax tree node associated with production
					// simple-type: bool

					s += "bool";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule simple-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule simple-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			simple_type.production_kind kind = (simple_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case simple_type.production_kind.g_simple_type_1:
					// traverse syntax tree node associated with production
					// simple-type: numeric-type

						m_numeric_type.Visit (visitor, appData);
				break;
				case simple_type.production_kind.g_simple_type_2:
					// traverse syntax tree node associated with production
					// simple-type: bool

						m_bool.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_numeric_type?.reparent (this);
			m_bool?.reparent (this);
		}

		//
		// initialize object associated with syntax rule simple-type
		//

		public void _init ()
		{
			m_numeric_type = null;
			m_bool = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule simple-type

		// counter of all nodes associated with syntax rule simple-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule simple-type
		[DataMember (Name = "m_numeric_type")] public numeric_type m_numeric_type { get; private set; }
		[DataMember (Name = "m_bool")] public SyntaxTreeToken m_bool { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule simple-type

		// delegate function (callback) prototype associated with syntax rule simple-type
		public delegate bool simple_type_Callback (SyntaxTreeCallbackReason reason, simple_type.production_kind kind, simple_type p_simple_type);

		// event associated with syntax rule simple-type
		public event simple_type_Callback simple_type_Event;

		// event trigger associated with syntax rule simple-type
		public bool Raise_simple_type_Event (SyntaxTreeCallbackReason reason, simple_type.production_kind kind, simple_type p_simple_type)
		{
			bool? status = simple_type_Event?.Invoke (reason, kind, p_simple_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule simple-type
		//
		// traverse syntax tree node associated with any production of syntax rule simple-type
		//

		public void Traverse (simple_type p_simple_type)
		{
			if (p_simple_type.isLocked())
				return;
			p_simple_type.dolock();
			simple_type.production_kind kind = (simple_type.production_kind) p_simple_type.kind;
			p_simple_type.turn_reset ();
			if (Raise_simple_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_simple_type))
			switch (kind)
			{
				case simple_type.production_kind.g_simple_type_1:
					// traverse syntax tree node associated with production
					// simple-type: numeric-type

					if (Raise_simple_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_type))
						Traverse (p_simple_type.m_numeric_type);
					p_simple_type.turn_inc ();
					Raise_simple_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_type);
				break;
				case simple_type.production_kind.g_simple_type_2:
					// traverse syntax tree node associated with production
					// simple-type: bool

				break;
			}
			Raise_simple_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_simple_type);
			p_simple_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule simple-type
		//

		public void TraverseCommon (simple_type p_simple_type)
		{
			simple_type.production_kind kind = (simple_type.production_kind) p_simple_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_simple_type))
			switch (kind)
			{
				case simple_type.production_kind.g_simple_type_1:
					// traverse syntax tree node associated with production
					// simple-type: numeric-type

						TraverseCommon (p_simple_type.m_numeric_type);
				break;
				case simple_type.production_kind.g_simple_type_2:
					// traverse syntax tree node associated with production
					// simple-type: bool

						TraverseCommon (p_simple_type.m_bool);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_simple_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule simple-type

		//
		// create syntax tree node associated with production
		// simple-type: numeric-type

		//

		public simple_type simple_type_1 (numeric_type p_numeric_type)
		{
			simple_type p_simple_type_ref = new simple_type(p_numeric_type);
			p_numeric_type.parent = p_simple_type_ref;
			Raise_simple_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_type.production_kind.g_simple_type_1, p_simple_type_ref);
			return p_simple_type_ref;
		}

		//
		// create syntax tree node associated with production
		// simple-type: bool

		//

		public simple_type simple_type_2 (SyntaxTreeToken p_token)
		{
			simple_type p_simple_type_ref = new simple_type(p_token);
			p_token.parent = p_simple_type_ref;
			Raise_simple_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_type.production_kind.g_simple_type_2, p_simple_type_ref);
			return p_simple_type_ref;
		}
		#endregion
	};
}
