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
	// class associated with syntax rule using-namespace-directive
	//

	[DataContract]
	public class	using_namespace_directive : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule using-namespace-directive
		public enum production_kind : ushort	// enumerated production(s) of syntax rule using-namespace-directive
		{
			g_using_namespace_directive_1 = 1,	// using namespace-name ';'

		};
		#endregion
		#region production markers associated with the syntax rule using-namespace-directive

		// markers associated with production: using-namespace-directive -> using namespace-name ';'

		public enum production_marker_1 : ushort
		{
			m_namespace_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule using-namespace-directive

		// Constructor declaration(s) associated with production(s) of syntax rule using-namespace-directive

		//
		// Constructor associated with the following production(s)
		// using-namespace-directive -> using namespace-name ';'

		//

		public using_namespace_directive (SyntaxTreeToken p_token, namespace_name p_namespace_name, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._using_namespace_directive_ID, (uint) production_kind.g_using_namespace_directive_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_using = p_token;
			children[1] = m_namespace_name = p_namespace_name;
			children[2] = m_semicolon = p_token_1;
		}

		public using_namespace_directive () { }

		// Copy constructor

		public using_namespace_directive (using_namespace_directive p_using_namespace_directive) : base (p_using_namespace_directive.id, p_using_namespace_directive.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_using_namespace_directive.appInfo;
			switch ((production_kind) p_using_namespace_directive.kind)
			{
				case production_kind.g_using_namespace_directive_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_using = (p_using_namespace_directive.m_using != null) ? new SyntaxTreeToken (p_using_namespace_directive.m_using) : null) != null) m_using.parent = this;
					if ((children [1] = m_namespace_name = (p_using_namespace_directive.m_namespace_name != null) ? new namespace_name (p_using_namespace_directive.m_namespace_name) : null) != null) m_namespace_name.parent = this;
					if ((children [2] = m_semicolon = (p_using_namespace_directive.m_semicolon != null) ? new SyntaxTreeToken (p_using_namespace_directive.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "using_namespace_directive" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new using_namespace_directive (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_using?.Dispose ();
			m_namespace_name?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule using-namespace-directive

		// Content changing function(s) associated with production(s) of syntax rule using-namespace-directive

		//
		// Content changing function associated with following production(s)
		// using-namespace-directive -> using namespace-name ';'

		//

		public void change(SyntaxTreeToken p_token, namespace_name p_namespace_name, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_using_namespace_directive_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_using = p_token;
			children [1] = m_namespace_name = p_namespace_name;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule using-namespace-directive
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_using != null) && m_using.checkInclusion (element) ||
				(m_namespace_name != null) && m_namespace_name.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule using-namespace-directive

		//
		// emit production tree node associated with any production of syntax rule using-namespace-directive
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_using_namespace_directive_1:
					// emit syntax tree node associated with production
					// using-namespace-directive: using namespace-name ';'

					s += m_using.Emit (depth - 1);
					s += " ";
					s += m_namespace_name.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule using-namespace-directive
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "using_namespace_directive (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_using_namespace_directive_1:
					// emit syntax tree node associated with production
					// using-namespace-directive: using namespace-name ';'

					s += "using";
					s += ' ';
					s += m_namespace_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule using-namespace-directive

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule using-namespace-directive with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			using_namespace_directive.production_kind kind = (using_namespace_directive.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case using_namespace_directive.production_kind.g_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// using-namespace-directive: using namespace-name ';'

						m_using.Visit (visitor, appData);
						m_namespace_name.Visit (visitor, appData);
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
			m_namespace_name?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule using-namespace-directive
		//

		public void _init ()
		{
			m_using = null;
			m_namespace_name = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule using-namespace-directive

		// counter of all nodes associated with syntax rule using-namespace-directive
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule using-namespace-directive
		[DataMember (Name = "m_using")] public SyntaxTreeToken m_using { get; private set; }
		[DataMember (Name = "m_namespace_name")] public namespace_name m_namespace_name { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule using-namespace-directive

		// delegate function (callback) prototype associated with syntax rule using-namespace-directive
		public delegate bool using_namespace_directive_Callback (SyntaxTreeCallbackReason reason, using_namespace_directive.production_kind kind, using_namespace_directive p_using_namespace_directive);

		// event associated with syntax rule using-namespace-directive
		public event using_namespace_directive_Callback using_namespace_directive_Event;

		// event trigger associated with syntax rule using-namespace-directive
		public bool Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason reason, using_namespace_directive.production_kind kind, using_namespace_directive p_using_namespace_directive)
		{
			bool? status = using_namespace_directive_Event?.Invoke (reason, kind, p_using_namespace_directive);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule using-namespace-directive
		//
		// traverse syntax tree node associated with any production of syntax rule using-namespace-directive
		//

		public void Traverse (using_namespace_directive p_using_namespace_directive)
		{
			if (p_using_namespace_directive.isLocked())
				return;
			p_using_namespace_directive.dolock();
			using_namespace_directive.production_kind kind = (using_namespace_directive.production_kind) p_using_namespace_directive.kind;
			p_using_namespace_directive.turn_reset ();
			if (Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_using_namespace_directive))
			switch (kind)
			{
				case using_namespace_directive.production_kind.g_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// using-namespace-directive: using namespace-name ';'

					if (Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_namespace_directive))
						Traverse (p_using_namespace_directive.m_namespace_name);
					p_using_namespace_directive.turn_inc ();
					Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_using_namespace_directive);
				break;
			}
			Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_using_namespace_directive);
			p_using_namespace_directive.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule using-namespace-directive
		//

		public void TraverseCommon (using_namespace_directive p_using_namespace_directive)
		{
			using_namespace_directive.production_kind kind = (using_namespace_directive.production_kind) p_using_namespace_directive.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_using_namespace_directive))
			switch (kind)
			{
				case using_namespace_directive.production_kind.g_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// using-namespace-directive: using namespace-name ';'

						TraverseCommon (p_using_namespace_directive.m_using);
						TraverseCommon (p_using_namespace_directive.m_namespace_name);
						TraverseCommon (p_using_namespace_directive.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_using_namespace_directive);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule using-namespace-directive

		//
		// create syntax tree node associated with production
		// using-namespace-directive: using namespace-name ';'

		//

		public using_namespace_directive using_namespace_directive_1 (SyntaxTreeToken p_token, namespace_name p_namespace_name, SyntaxTreeToken p_token_1)
		{
			using_namespace_directive p_using_namespace_directive_ref = new using_namespace_directive(p_token, p_namespace_name, p_token_1);
			p_token.parent = p_using_namespace_directive_ref;
			p_namespace_name.parent = p_using_namespace_directive_ref;
			p_token_1.parent = p_using_namespace_directive_ref;
			Raise_using_namespace_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, using_namespace_directive.production_kind.g_using_namespace_directive_1, p_using_namespace_directive_ref);
			return p_using_namespace_directive_ref;
		}
		#endregion
	};
}
