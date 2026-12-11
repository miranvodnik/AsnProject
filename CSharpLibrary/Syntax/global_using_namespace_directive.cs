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
	// class associated with syntax rule global-using-namespace-directive
	//

	[DataContract]
	public class	global_using_namespace_directive : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-using-namespace-directive
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-using-namespace-directive
		{
			g_global_using_namespace_directive_1 = 1,	// global using namespace-name ';'

		};
		#endregion
		#region production markers associated with the syntax rule global-using-namespace-directive

		// markers associated with production: global-using-namespace-directive -> global using namespace-name ';'

		public enum production_marker_1 : ushort
		{
			m_namespace_name,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-using-namespace-directive

		// Constructor declaration(s) associated with production(s) of syntax rule global-using-namespace-directive

		//
		// Constructor associated with the following production(s)
		// global-using-namespace-directive -> global using namespace-name ';'

		//

		public global_using_namespace_directive (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, namespace_name p_namespace_name, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._global_using_namespace_directive_ID, (uint) production_kind.g_global_using_namespace_directive_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_global = p_token;
			children[1] = m_using = p_token_1;
			children[2] = m_namespace_name = p_namespace_name;
			children[3] = m_semicolon = p_token_2;
		}

		public global_using_namespace_directive () { }

		// Copy constructor

		public global_using_namespace_directive (global_using_namespace_directive p_global_using_namespace_directive) : base (p_global_using_namespace_directive.id, p_global_using_namespace_directive.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_using_namespace_directive.appInfo;
			switch ((production_kind) p_global_using_namespace_directive.kind)
			{
				case production_kind.g_global_using_namespace_directive_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_global = (p_global_using_namespace_directive.m_global != null) ? new SyntaxTreeToken (p_global_using_namespace_directive.m_global) : null) != null) m_global.parent = this;
					if ((children [1] = m_using = (p_global_using_namespace_directive.m_using != null) ? new SyntaxTreeToken (p_global_using_namespace_directive.m_using) : null) != null) m_using.parent = this;
					if ((children [2] = m_namespace_name = (p_global_using_namespace_directive.m_namespace_name != null) ? new namespace_name (p_global_using_namespace_directive.m_namespace_name) : null) != null) m_namespace_name.parent = this;
					if ((children [3] = m_semicolon = (p_global_using_namespace_directive.m_semicolon != null) ? new SyntaxTreeToken (p_global_using_namespace_directive.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_using_namespace_directive" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_using_namespace_directive (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_global?.Dispose ();
			m_using?.Dispose ();
			m_namespace_name?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-using-namespace-directive

		// Content changing function(s) associated with production(s) of syntax rule global-using-namespace-directive

		//
		// Content changing function associated with following production(s)
		// global-using-namespace-directive -> global using namespace-name ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, namespace_name p_namespace_name, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_using_namespace_directive_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_global = p_token;
			children [1] = m_using = p_token_1;
			children [2] = m_namespace_name = p_namespace_name;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-using-namespace-directive
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_global != null) && m_global.checkInclusion (element) ||
				(m_using != null) && m_using.checkInclusion (element) ||
				(m_namespace_name != null) && m_namespace_name.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-using-namespace-directive

		//
		// emit production tree node associated with any production of syntax rule global-using-namespace-directive
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_global_using_namespace_directive_1:
					// emit syntax tree node associated with production
					// global-using-namespace-directive: global using namespace-name ';'

					s += m_global.Emit (depth - 1);
					s += " ";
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
		// emit production tree node associated with any production of syntax rule global-using-namespace-directive
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "global_using_namespace_directive (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_global_using_namespace_directive_1:
					// emit syntax tree node associated with production
					// global-using-namespace-directive: global using namespace-name ';'

					s += "global";
					s += ' ';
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-using-namespace-directive

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-using-namespace-directive with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			global_using_namespace_directive.production_kind kind = (global_using_namespace_directive.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case global_using_namespace_directive.production_kind.g_global_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// global-using-namespace-directive: global using namespace-name ';'

						m_global.Visit (visitor, appData);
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

			m_global?.reparent (this);
			m_using?.reparent (this);
			m_namespace_name?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule global-using-namespace-directive
		//

		public void _init ()
		{
			m_global = null;
			m_using = null;
			m_namespace_name = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-using-namespace-directive

		// counter of all nodes associated with syntax rule global-using-namespace-directive
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-using-namespace-directive
		[DataMember (Name = "m_global")] public SyntaxTreeToken m_global { get; private set; }
		[DataMember (Name = "m_using")] public SyntaxTreeToken m_using { get; private set; }
		[DataMember (Name = "m_namespace_name")] public namespace_name m_namespace_name { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-using-namespace-directive

		// delegate function (callback) prototype associated with syntax rule global-using-namespace-directive
		public delegate bool global_using_namespace_directive_Callback (SyntaxTreeCallbackReason reason, global_using_namespace_directive.production_kind kind, global_using_namespace_directive p_global_using_namespace_directive);

		// event associated with syntax rule global-using-namespace-directive
		public event global_using_namespace_directive_Callback global_using_namespace_directive_Event;

		// event trigger associated with syntax rule global-using-namespace-directive
		public bool Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason reason, global_using_namespace_directive.production_kind kind, global_using_namespace_directive p_global_using_namespace_directive)
		{
			bool? status = global_using_namespace_directive_Event?.Invoke (reason, kind, p_global_using_namespace_directive);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-using-namespace-directive
		//
		// traverse syntax tree node associated with any production of syntax rule global-using-namespace-directive
		//

		public void Traverse (global_using_namespace_directive p_global_using_namespace_directive)
		{
			if (p_global_using_namespace_directive.isLocked())
				return;
			p_global_using_namespace_directive.dolock();
			global_using_namespace_directive.production_kind kind = (global_using_namespace_directive.production_kind) p_global_using_namespace_directive.kind;
			p_global_using_namespace_directive.turn_reset ();
			if (Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_global_using_namespace_directive))
			switch (kind)
			{
				case global_using_namespace_directive.production_kind.g_global_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// global-using-namespace-directive: global using namespace-name ';'

					if (Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_using_namespace_directive))
						Traverse (p_global_using_namespace_directive.m_namespace_name);
					p_global_using_namespace_directive.turn_inc ();
					Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_using_namespace_directive);
				break;
			}
			Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_global_using_namespace_directive);
			p_global_using_namespace_directive.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-using-namespace-directive
		//

		public void TraverseCommon (global_using_namespace_directive p_global_using_namespace_directive)
		{
			global_using_namespace_directive.production_kind kind = (global_using_namespace_directive.production_kind) p_global_using_namespace_directive.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_global_using_namespace_directive))
			switch (kind)
			{
				case global_using_namespace_directive.production_kind.g_global_using_namespace_directive_1:
					// traverse syntax tree node associated with production
					// global-using-namespace-directive: global using namespace-name ';'

						TraverseCommon (p_global_using_namespace_directive.m_global);
						TraverseCommon (p_global_using_namespace_directive.m_using);
						TraverseCommon (p_global_using_namespace_directive.m_namespace_name);
						TraverseCommon (p_global_using_namespace_directive.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_global_using_namespace_directive);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-using-namespace-directive

		//
		// create syntax tree node associated with production
		// global-using-namespace-directive: global using namespace-name ';'

		//

		public global_using_namespace_directive global_using_namespace_directive_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, namespace_name p_namespace_name, SyntaxTreeToken p_token_2)
		{
			global_using_namespace_directive p_global_using_namespace_directive_ref = new global_using_namespace_directive(p_token, p_token_1, p_namespace_name, p_token_2);
			p_token.parent = p_global_using_namespace_directive_ref;
			p_token_1.parent = p_global_using_namespace_directive_ref;
			p_namespace_name.parent = p_global_using_namespace_directive_ref;
			p_token_2.parent = p_global_using_namespace_directive_ref;
			Raise_global_using_namespace_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_using_namespace_directive.production_kind.g_global_using_namespace_directive_1, p_global_using_namespace_directive_ref);
			return p_global_using_namespace_directive_ref;
		}
		#endregion
	};
}
