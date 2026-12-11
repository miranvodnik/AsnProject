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
	// class associated with syntax rule using-directive
	//

	[DataContract]
	public class	using_directive : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule using-directive
		public enum production_kind : ushort	// enumerated production(s) of syntax rule using-directive
		{
			g_using_directive_1 = 1,	// using-alias-directive

			g_using_directive_2 = 2,	// using-namespace-directive

			g_using_directive_3 = 3,	// using-static-directive

		};
		#endregion
		#region production markers associated with the syntax rule using-directive

		// markers associated with production: using-directive -> using-alias-directive

		public enum production_marker_1 : ushort
		{
			m_using_alias_directive,
			final
		};

		// markers associated with production: using-directive -> using-namespace-directive

		public enum production_marker_2 : ushort
		{
			m_using_namespace_directive,
			final
		};

		// markers associated with production: using-directive -> using-static-directive

		public enum production_marker_3 : ushort
		{
			m_using_static_directive,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule using-directive

		// Constructor declaration(s) associated with production(s) of syntax rule using-directive

		//
		// Constructor associated with the following production(s)
		// using-directive -> using-alias-directive

		//

		public using_directive (using_alias_directive p_using_alias_directive) : base ((uint) ProductionID._using_directive_ID, (uint) production_kind.g_using_directive_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_using_alias_directive = p_using_alias_directive;
		}

		//
		// Constructor associated with the following production(s)
		// using-directive -> using-namespace-directive

		//

		public using_directive (using_namespace_directive p_using_namespace_directive) : base ((uint) ProductionID._using_directive_ID, (uint) production_kind.g_using_directive_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_using_namespace_directive = p_using_namespace_directive;
		}

		//
		// Constructor associated with the following production(s)
		// using-directive -> using-static-directive

		//

		public using_directive (using_static_directive p_using_static_directive) : base ((uint) ProductionID._using_directive_ID, (uint) production_kind.g_using_directive_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_using_static_directive = p_using_static_directive;
		}

		public using_directive () { }

		// Copy constructor

		public using_directive (using_directive p_using_directive) : base (p_using_directive.id, p_using_directive.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_using_directive.appInfo;
			switch ((production_kind) p_using_directive.kind)
			{
				case production_kind.g_using_directive_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_using_alias_directive = (p_using_directive.m_using_alias_directive != null) ? new using_alias_directive (p_using_directive.m_using_alias_directive) : null) != null) m_using_alias_directive.parent = this;
					break;
				case production_kind.g_using_directive_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_using_namespace_directive = (p_using_directive.m_using_namespace_directive != null) ? new using_namespace_directive (p_using_directive.m_using_namespace_directive) : null) != null) m_using_namespace_directive.parent = this;
					break;
				case production_kind.g_using_directive_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_using_static_directive = (p_using_directive.m_using_static_directive != null) ? new using_static_directive (p_using_directive.m_using_static_directive) : null) != null) m_using_static_directive.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "using_directive" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new using_directive (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_using_alias_directive?.Dispose ();
			m_using_namespace_directive?.Dispose ();
			m_using_static_directive?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule using-directive

		// Content changing function(s) associated with production(s) of syntax rule using-directive

		//
		// Content changing function associated with following production(s)
		// using-directive -> using-alias-directive

		//

		public void change(using_alias_directive p_using_alias_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_directive_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_using_alias_directive = p_using_alias_directive;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// using-directive -> using-namespace-directive

		//

		public void change(using_namespace_directive p_using_namespace_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_directive_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_using_namespace_directive = p_using_namespace_directive;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// using-directive -> using-static-directive

		//

		public void change(using_static_directive p_using_static_directive)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_directive_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_using_static_directive = p_using_static_directive;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule using-directive
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_using_alias_directive != null) && m_using_alias_directive.checkInclusion (element) ||
				(m_using_namespace_directive != null) && m_using_namespace_directive.checkInclusion (element) ||
				(m_using_static_directive != null) && m_using_static_directive.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule using-directive

		//
		// emit production tree node associated with any production of syntax rule using-directive
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_using_directive_1:
					// emit syntax tree node associated with production
					// using-directive: using-alias-directive

					s += m_using_alias_directive.Emit (depth - 1);
				break;
				case production_kind.g_using_directive_2:
					// emit syntax tree node associated with production
					// using-directive: using-namespace-directive

					s += m_using_namespace_directive.Emit (depth - 1);
				break;
				case production_kind.g_using_directive_3:
					// emit syntax tree node associated with production
					// using-directive: using-static-directive

					s += m_using_static_directive.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule using-directive
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "using_directive (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_using_directive_1:
					// emit syntax tree node associated with production
					// using-directive: using-alias-directive

					s += m_using_alias_directive.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_using_directive_2:
					// emit syntax tree node associated with production
					// using-directive: using-namespace-directive

					s += m_using_namespace_directive.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_using_directive_3:
					// emit syntax tree node associated with production
					// using-directive: using-static-directive

					s += m_using_static_directive.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule using-directive

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule using-directive with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			using_directive.production_kind kind = (using_directive.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case using_directive.production_kind.g_using_directive_1:
					// traverse syntax tree node associated with production
					// using-directive: using-alias-directive

						m_using_alias_directive.Visit (visitor, appData);
				break;
				case using_directive.production_kind.g_using_directive_2:
					// traverse syntax tree node associated with production
					// using-directive: using-namespace-directive

						m_using_namespace_directive.Visit (visitor, appData);
				break;
				case using_directive.production_kind.g_using_directive_3:
					// traverse syntax tree node associated with production
					// using-directive: using-static-directive

						m_using_static_directive.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_using_alias_directive?.reparent (this);
			m_using_namespace_directive?.reparent (this);
			m_using_static_directive?.reparent (this);
		}

		//
		// initialize object associated with syntax rule using-directive
		//

		public void _init ()
		{
			m_using_alias_directive = null;
			m_using_namespace_directive = null;
			m_using_static_directive = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule using-directive

		// counter of all nodes associated with syntax rule using-directive
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule using-directive
		[DataMember (Name = "m_using_alias_directive")] public using_alias_directive m_using_alias_directive { get; private set; }
		[DataMember (Name = "m_using_namespace_directive")] public using_namespace_directive m_using_namespace_directive { get; private set; }
		[DataMember (Name = "m_using_static_directive")] public using_static_directive m_using_static_directive { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule using-directive

		// delegate function (callback) prototype associated with syntax rule using-directive
		public delegate bool using_directive_Callback (SyntaxTreeCallbackReason reason, using_directive.production_kind kind, using_directive p_using_directive);

		// event associated with syntax rule using-directive
		public event using_directive_Callback using_directive_Event;

		// event trigger associated with syntax rule using-directive
		public bool Raise_using_directive_Event (SyntaxTreeCallbackReason reason, using_directive.production_kind kind, using_directive p_using_directive)
		{
			bool? status = using_directive_Event?.Invoke (reason, kind, p_using_directive);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule using-directive
		//
		// traverse syntax tree node associated with any production of syntax rule using-directive
		//

		public void Traverse (using_directive p_using_directive)
		{
			if (p_using_directive.isLocked())
				return;
			p_using_directive.dolock();
			using_directive.production_kind kind = (using_directive.production_kind) p_using_directive.kind;
			p_using_directive.turn_reset ();
			if (Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_using_directive))
			switch (kind)
			{
				case using_directive.production_kind.g_using_directive_1:
					// traverse syntax tree node associated with production
					// using-directive: using-alias-directive

					if (Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive))
						Traverse (p_using_directive.m_using_alias_directive);
					p_using_directive.turn_inc ();
					Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive);
				break;
				case using_directive.production_kind.g_using_directive_2:
					// traverse syntax tree node associated with production
					// using-directive: using-namespace-directive

					if (Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive))
						Traverse (p_using_directive.m_using_namespace_directive);
					p_using_directive.turn_inc ();
					Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive);
				break;
				case using_directive.production_kind.g_using_directive_3:
					// traverse syntax tree node associated with production
					// using-directive: using-static-directive

					if (Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive))
						Traverse (p_using_directive.m_using_static_directive);
					p_using_directive.turn_inc ();
					Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_directive);
				break;
			}
			Raise_using_directive_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_using_directive);
			p_using_directive.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule using-directive
		//

		public void TraverseCommon (using_directive p_using_directive)
		{
			using_directive.production_kind kind = (using_directive.production_kind) p_using_directive.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_using_directive))
			switch (kind)
			{
				case using_directive.production_kind.g_using_directive_1:
					// traverse syntax tree node associated with production
					// using-directive: using-alias-directive

						TraverseCommon (p_using_directive.m_using_alias_directive);
				break;
				case using_directive.production_kind.g_using_directive_2:
					// traverse syntax tree node associated with production
					// using-directive: using-namespace-directive

						TraverseCommon (p_using_directive.m_using_namespace_directive);
				break;
				case using_directive.production_kind.g_using_directive_3:
					// traverse syntax tree node associated with production
					// using-directive: using-static-directive

						TraverseCommon (p_using_directive.m_using_static_directive);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_using_directive);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule using-directive

		//
		// create syntax tree node associated with production
		// using-directive: using-alias-directive

		//

		public using_directive using_directive_1 (using_alias_directive p_using_alias_directive)
		{
			using_directive p_using_directive_ref = new using_directive(p_using_alias_directive);
			p_using_alias_directive.parent = p_using_directive_ref;
			Raise_using_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_directive.production_kind.g_using_directive_1, p_using_directive_ref);
			return p_using_directive_ref;
		}

		//
		// create syntax tree node associated with production
		// using-directive: using-namespace-directive

		//

		public using_directive using_directive_2 (using_namespace_directive p_using_namespace_directive)
		{
			using_directive p_using_directive_ref = new using_directive(p_using_namespace_directive);
			p_using_namespace_directive.parent = p_using_directive_ref;
			Raise_using_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_directive.production_kind.g_using_directive_2, p_using_directive_ref);
			return p_using_directive_ref;
		}

		//
		// create syntax tree node associated with production
		// using-directive: using-static-directive

		//

		public using_directive using_directive_3 (using_static_directive p_using_static_directive)
		{
			using_directive p_using_directive_ref = new using_directive(p_using_static_directive);
			p_using_static_directive.parent = p_using_directive_ref;
			Raise_using_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_directive.production_kind.g_using_directive_3, p_using_directive_ref);
			return p_using_directive_ref;
		}
		#endregion
	};
}
