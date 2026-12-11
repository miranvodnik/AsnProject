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
	// class associated with syntax rule extern-alias-directive
	//

	[DataContract]
	public class	extern_alias_directive : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule extern-alias-directive
		public enum production_kind : ushort	// enumerated production(s) of syntax rule extern-alias-directive
		{
			g_extern_alias_directive_1 = 1,	// extern alias identifier ';'

		};
		#endregion
		#region production markers associated with the syntax rule extern-alias-directive

		// markers associated with production: extern-alias-directive -> extern alias identifier ';'

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule extern-alias-directive

		// Constructor declaration(s) associated with production(s) of syntax rule extern-alias-directive

		//
		// Constructor associated with the following production(s)
		// extern-alias-directive -> extern alias identifier ';'

		//

		public extern_alias_directive (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._extern_alias_directive_ID, (uint) production_kind.g_extern_alias_directive_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_extern = p_token;
			children[1] = m_alias = p_token_1;
			children[2] = m_identifier = p_identifier;
			children[3] = m_semicolon = p_token_2;
		}

		public extern_alias_directive () { }

		// Copy constructor

		public extern_alias_directive (extern_alias_directive p_extern_alias_directive) : base (p_extern_alias_directive.id, p_extern_alias_directive.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_extern_alias_directive.appInfo;
			switch ((production_kind) p_extern_alias_directive.kind)
			{
				case production_kind.g_extern_alias_directive_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_extern = (p_extern_alias_directive.m_extern != null) ? new SyntaxTreeToken (p_extern_alias_directive.m_extern) : null) != null) m_extern.parent = this;
					if ((children [1] = m_alias = (p_extern_alias_directive.m_alias != null) ? new SyntaxTreeToken (p_extern_alias_directive.m_alias) : null) != null) m_alias.parent = this;
					if ((children [2] = m_identifier = (p_extern_alias_directive.m_identifier != null) ? new identifier (p_extern_alias_directive.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [3] = m_semicolon = (p_extern_alias_directive.m_semicolon != null) ? new SyntaxTreeToken (p_extern_alias_directive.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "extern_alias_directive" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new extern_alias_directive (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_extern?.Dispose ();
			m_alias?.Dispose ();
			m_identifier?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule extern-alias-directive

		// Content changing function(s) associated with production(s) of syntax rule extern-alias-directive

		//
		// Content changing function associated with following production(s)
		// extern-alias-directive -> extern alias identifier ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_alias_directive_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_extern = p_token;
			children [1] = m_alias = p_token_1;
			children [2] = m_identifier = p_identifier;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule extern-alias-directive
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_alias != null) && m_alias.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule extern-alias-directive

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directive
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_extern_alias_directive_1:
					// emit syntax tree node associated with production
					// extern-alias-directive: extern alias identifier ';'

					s += m_extern.Emit (depth - 1);
					s += " ";
					s += m_alias.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directive
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "extern_alias_directive (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_extern_alias_directive_1:
					// emit syntax tree node associated with production
					// extern-alias-directive: extern alias identifier ';'

					s += "extern";
					s += ' ';
					s += "alias";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule extern-alias-directive

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directive with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			extern_alias_directive.production_kind kind = (extern_alias_directive.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case extern_alias_directive.production_kind.g_extern_alias_directive_1:
					// traverse syntax tree node associated with production
					// extern-alias-directive: extern alias identifier ';'

						m_extern.Visit (visitor, appData);
						m_alias.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_extern?.reparent (this);
			m_alias?.reparent (this);
			m_identifier?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule extern-alias-directive
		//

		public void _init ()
		{
			m_extern = null;
			m_alias = null;
			m_identifier = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule extern-alias-directive

		// counter of all nodes associated with syntax rule extern-alias-directive
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule extern-alias-directive
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_alias")] public SyntaxTreeToken m_alias { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule extern-alias-directive

		// delegate function (callback) prototype associated with syntax rule extern-alias-directive
		public delegate bool extern_alias_directive_Callback (SyntaxTreeCallbackReason reason, extern_alias_directive.production_kind kind, extern_alias_directive p_extern_alias_directive);

		// event associated with syntax rule extern-alias-directive
		public event extern_alias_directive_Callback extern_alias_directive_Event;

		// event trigger associated with syntax rule extern-alias-directive
		public bool Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason reason, extern_alias_directive.production_kind kind, extern_alias_directive p_extern_alias_directive)
		{
			bool? status = extern_alias_directive_Event?.Invoke (reason, kind, p_extern_alias_directive);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule extern-alias-directive
		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directive
		//

		public void Traverse (extern_alias_directive p_extern_alias_directive)
		{
			if (p_extern_alias_directive.isLocked())
				return;
			p_extern_alias_directive.dolock();
			extern_alias_directive.production_kind kind = (extern_alias_directive.production_kind) p_extern_alias_directive.kind;
			p_extern_alias_directive.turn_reset ();
			if (Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_extern_alias_directive))
			switch (kind)
			{
				case extern_alias_directive.production_kind.g_extern_alias_directive_1:
					// traverse syntax tree node associated with production
					// extern-alias-directive: extern alias identifier ';'

					if (Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_extern_alias_directive))
						Traverse (p_extern_alias_directive.m_identifier);
					p_extern_alias_directive.turn_inc ();
					Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_extern_alias_directive);
				break;
			}
			Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_extern_alias_directive);
			p_extern_alias_directive.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directive
		//

		public void TraverseCommon (extern_alias_directive p_extern_alias_directive)
		{
			extern_alias_directive.production_kind kind = (extern_alias_directive.production_kind) p_extern_alias_directive.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_extern_alias_directive))
			switch (kind)
			{
				case extern_alias_directive.production_kind.g_extern_alias_directive_1:
					// traverse syntax tree node associated with production
					// extern-alias-directive: extern alias identifier ';'

						TraverseCommon (p_extern_alias_directive.m_extern);
						TraverseCommon (p_extern_alias_directive.m_alias);
						TraverseCommon (p_extern_alias_directive.m_identifier);
						TraverseCommon (p_extern_alias_directive.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_extern_alias_directive);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule extern-alias-directive

		//
		// create syntax tree node associated with production
		// extern-alias-directive: extern alias identifier ';'

		//

		public extern_alias_directive extern_alias_directive_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, identifier p_identifier, SyntaxTreeToken p_token_2)
		{
			extern_alias_directive p_extern_alias_directive_ref = new extern_alias_directive(p_token, p_token_1, p_identifier, p_token_2);
			p_token.parent = p_extern_alias_directive_ref;
			p_token_1.parent = p_extern_alias_directive_ref;
			p_identifier.parent = p_extern_alias_directive_ref;
			p_token_2.parent = p_extern_alias_directive_ref;
			Raise_extern_alias_directive_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_alias_directive.production_kind.g_extern_alias_directive_1, p_extern_alias_directive_ref);
			return p_extern_alias_directive_ref;
		}
		#endregion
	};
}
