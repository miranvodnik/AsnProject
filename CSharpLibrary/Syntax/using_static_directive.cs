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
	// class associated with syntax rule using-static-directive
	//

	[DataContract]
	public class	using_static_directive : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule using-static-directive
		public enum production_kind : ushort	// enumerated production(s) of syntax rule using-static-directive
		{
			g_using_static_directive_1 = 1,	// using static type-name ';'

		};
		#endregion
		#region production markers associated with the syntax rule using-static-directive

		// markers associated with production: using-static-directive -> using static type-name ';'

		public enum production_marker_1 : ushort
		{
			m_type_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule using-static-directive

		// Constructor declaration(s) associated with production(s) of syntax rule using-static-directive

		//
		// Constructor associated with the following production(s)
		// using-static-directive -> using static type-name ';'

		//

		public using_static_directive (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type_name p_type_name, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._using_static_directive_ID, (uint) production_kind.g_using_static_directive_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_using = p_token;
			children[1] = m_static = p_token_1;
			children[2] = m_type_name = p_type_name;
			children[3] = m_semicolon = p_token_2;
		}

		public using_static_directive () { }

		// Copy constructor

		public using_static_directive (using_static_directive p_using_static_directive) : base (p_using_static_directive.id, p_using_static_directive.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_using_static_directive.appInfo;
			switch ((production_kind) p_using_static_directive.kind)
			{
				case production_kind.g_using_static_directive_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_using = (p_using_static_directive.m_using != null) ? new SyntaxTreeToken (p_using_static_directive.m_using) : null) != null) m_using.parent = this;
					if ((children [1] = m_static = (p_using_static_directive.m_static != null) ? new SyntaxTreeToken (p_using_static_directive.m_static) : null) != null) m_static.parent = this;
					if ((children [2] = m_type_name = (p_using_static_directive.m_type_name != null) ? new type_name (p_using_static_directive.m_type_name) : null) != null) m_type_name.parent = this;
					if ((children [3] = m_semicolon = (p_using_static_directive.m_semicolon != null) ? new SyntaxTreeToken (p_using_static_directive.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "using_static_directive" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new using_static_directive (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_using?.Dispose ();
			m_static?.Dispose ();
			m_type_name?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule using-static-directive

		// Content changing function(s) associated with production(s) of syntax rule using-static-directive

		//
		// Content changing function associated with following production(s)
		// using-static-directive -> using static type-name ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type_name p_type_name, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_static_directive_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_using = p_token;
			children [1] = m_static = p_token_1;
			children [2] = m_type_name = p_type_name;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule using-static-directive
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_using != null) && m_using.checkInclusion (element) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_type_name != null) && m_type_name.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule using-static-directive

		//
		// emit production tree node associated with any production of syntax rule using-static-directive
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_using_static_directive_1:
					// emit syntax tree node associated with production
					// using-static-directive: using static type-name ';'

					s += m_using.Emit (depth - 1);
					s += " ";
					s += m_static.Emit (depth - 1);
					s += " ";
					s += m_type_name.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule using-static-directive
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "using_static_directive (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_using_static_directive_1:
					// emit syntax tree node associated with production
					// using-static-directive: using static type-name ';'

					s += "using";
					s += ' ';
					s += "static";
					s += ' ';
					s += m_type_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule using-static-directive

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule using-static-directive with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			using_static_directive.production_kind kind = (using_static_directive.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case using_static_directive.production_kind.g_using_static_directive_1:
					// traverse syntax tree node associated with production
					// using-static-directive: using static type-name ';'

						m_using.Visit (visitor, appData);
						m_static.Visit (visitor, appData);
						m_type_name.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_using?.reparent (this);
			m_static?.reparent (this);
			m_type_name?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule using-static-directive
		//

		public void _init ()
		{
			m_using = null;
			m_static = null;
			m_type_name = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule using-static-directive

		// counter of all nodes associated with syntax rule using-static-directive
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule using-static-directive
		[DataMember (Name = "m_using")] public SyntaxTreeToken m_using { get; private set; }
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_type_name")] public type_name m_type_name { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule using-static-directive

		// delegate function (callback) prototype associated with syntax rule using-static-directive
		public delegate bool using_static_directive_Callback (SyntaxTreeCallbackReason reason, using_static_directive.production_kind kind, using_static_directive p_using_static_directive);

		// event associated with syntax rule using-static-directive
		public event using_static_directive_Callback using_static_directive_Event;

		// event trigger associated with syntax rule using-static-directive
		public bool Raise_using_static_directive_Event (SyntaxTreeCallbackReason reason, using_static_directive.production_kind kind, using_static_directive p_using_static_directive)
		{
			bool? status = using_static_directive_Event?.Invoke (reason, kind, p_using_static_directive);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule using-static-directive
		//
		// traverse syntax tree node associated with any production of syntax rule using-static-directive
		//

		public void Traverse (using_static_directive p_using_static_directive)
		{
			if (p_using_static_directive.isLocked())
				return;
			p_using_static_directive.dolock();
			using_static_directive.production_kind kind = (using_static_directive.production_kind) p_using_static_directive.kind;
			p_using_static_directive.turn_reset ();
			if (Raise_using_static_directive_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_using_static_directive))
			switch (kind)
			{
				case using_static_directive.production_kind.g_using_static_directive_1:
					// traverse syntax tree node associated with production
					// using-static-directive: using static type-name ';'

					if (Raise_using_static_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_static_directive))
						Traverse (p_using_static_directive.m_type_name);
					p_using_static_directive.turn_inc ();
					Raise_using_static_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_static_directive);
				break;
			}
			Raise_using_static_directive_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_using_static_directive);
			p_using_static_directive.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule using-static-directive
		//

		public void TraverseCommon (using_static_directive p_using_static_directive)
		{
			using_static_directive.production_kind kind = (using_static_directive.production_kind) p_using_static_directive.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_using_static_directive))
			switch (kind)
			{
				case using_static_directive.production_kind.g_using_static_directive_1:
					// traverse syntax tree node associated with production
					// using-static-directive: using static type-name ';'

						TraverseCommon (p_using_static_directive.m_using);
						TraverseCommon (p_using_static_directive.m_static);
						TraverseCommon (p_using_static_directive.m_type_name);
						TraverseCommon (p_using_static_directive.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_using_static_directive);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule using-static-directive

		//
		// create syntax tree node associated with production
		// using-static-directive: using static type-name ';'

		//

		public using_static_directive using_static_directive_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type_name p_type_name, SyntaxTreeToken p_token_2)
		{
			using_static_directive p_using_static_directive_ref = new using_static_directive(p_token, p_token_1, p_type_name, p_token_2);
			p_token.parent = p_using_static_directive_ref;
			p_token_1.parent = p_using_static_directive_ref;
			p_type_name.parent = p_using_static_directive_ref;
			p_token_2.parent = p_using_static_directive_ref;
			Raise_using_static_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_static_directive.production_kind.g_using_static_directive_1, p_using_static_directive_ref);
			return p_using_static_directive_ref;
		}
		#endregion
	};
}
