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
	// class associated with syntax rule namespace-body
	//

	[DataContract]
	public class	namespace_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-body
		{
			g_namespace_body_1 = 1,	// '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule namespace-body

		// markers associated with production: namespace-body -> '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

		public enum production_marker_1 : ushort
		{
			m_extern_alias_directives_optional,
			m_using_directives_optional,
			m_namespace_member_declarations_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-body

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-body

		//
		// Constructor associated with the following production(s)
		// namespace-body -> '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

		//

		public namespace_body (SyntaxTreeToken p_token, extern_alias_directives_optional p_extern_alias_directives_optional, using_directives_optional p_using_directives_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._namespace_body_ID, (uint) production_kind.g_namespace_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_lcb = p_token;
			children[1] = m_extern_alias_directives_optional = p_extern_alias_directives_optional;
			children[2] = m_using_directives_optional = p_using_directives_optional;
			children[3] = m_namespace_member_declarations_optional = p_namespace_member_declarations_optional;
			children[4] = m_rcb = p_token_1;
		}

		public namespace_body () { }

		// Copy constructor

		public namespace_body (namespace_body p_namespace_body) : base (p_namespace_body.id, p_namespace_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_body.appInfo;
			switch ((production_kind) p_namespace_body.kind)
			{
				case production_kind.g_namespace_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_lcb = (p_namespace_body.m_lcb != null) ? new SyntaxTreeToken (p_namespace_body.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_extern_alias_directives_optional = (p_namespace_body.m_extern_alias_directives_optional != null) ? new extern_alias_directives_optional (p_namespace_body.m_extern_alias_directives_optional) : null) != null) m_extern_alias_directives_optional.parent = this;
					if ((children [2] = m_using_directives_optional = (p_namespace_body.m_using_directives_optional != null) ? new using_directives_optional (p_namespace_body.m_using_directives_optional) : null) != null) m_using_directives_optional.parent = this;
					if ((children [3] = m_namespace_member_declarations_optional = (p_namespace_body.m_namespace_member_declarations_optional != null) ? new namespace_member_declarations_optional (p_namespace_body.m_namespace_member_declarations_optional) : null) != null) m_namespace_member_declarations_optional.parent = this;
					if ((children [4] = m_rcb = (p_namespace_body.m_rcb != null) ? new SyntaxTreeToken (p_namespace_body.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_extern_alias_directives_optional?.Dispose ();
			m_using_directives_optional?.Dispose ();
			m_namespace_member_declarations_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-body

		// Content changing function(s) associated with production(s) of syntax rule namespace-body

		//
		// Content changing function associated with following production(s)
		// namespace-body -> '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

		//

		public void change(SyntaxTreeToken p_token, extern_alias_directives_optional p_extern_alias_directives_optional, using_directives_optional p_using_directives_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_lcb = p_token;
			children [1] = m_extern_alias_directives_optional = p_extern_alias_directives_optional;
			children [2] = m_using_directives_optional = p_using_directives_optional;
			children [3] = m_namespace_member_declarations_optional = p_namespace_member_declarations_optional;
			children [4] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_extern_alias_directives_optional != null) && m_extern_alias_directives_optional.checkInclusion (element) ||
				(m_using_directives_optional != null) && m_using_directives_optional.checkInclusion (element) ||
				(m_namespace_member_declarations_optional != null) && m_namespace_member_declarations_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-body

		//
		// emit production tree node associated with any production of syntax rule namespace-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_namespace_body_1:
					// emit syntax tree node associated with production
					// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_extern_alias_directives_optional.Emit (depth - 1);
					s += " ";
					s += m_using_directives_optional.Emit (depth - 1);
					s += " ";
					s += m_namespace_member_declarations_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "namespace_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_namespace_body_1:
					// emit syntax tree node associated with production
					// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

					s += "lcb";
					s += ' ';
					s += m_extern_alias_directives_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_using_directives_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_namespace_member_declarations_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			namespace_body.production_kind kind = (namespace_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case namespace_body.production_kind.g_namespace_body_1:
					// traverse syntax tree node associated with production
					// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

						m_lcb.Visit (visitor, appData);
						m_extern_alias_directives_optional.Visit (visitor, appData);
						m_using_directives_optional.Visit (visitor, appData);
						m_namespace_member_declarations_optional.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_extern_alias_directives_optional?.reparent (this);
			m_using_directives_optional?.reparent (this);
			m_namespace_member_declarations_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule namespace-body
		//

		public void _init ()
		{
			m_lcb = null;
			m_extern_alias_directives_optional = null;
			m_using_directives_optional = null;
			m_namespace_member_declarations_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-body

		// counter of all nodes associated with syntax rule namespace-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-body
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_extern_alias_directives_optional")] public extern_alias_directives_optional m_extern_alias_directives_optional { get; private set; }
		[DataMember (Name = "m_using_directives_optional")] public using_directives_optional m_using_directives_optional { get; private set; }
		[DataMember (Name = "m_namespace_member_declarations_optional")] public namespace_member_declarations_optional m_namespace_member_declarations_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-body

		// delegate function (callback) prototype associated with syntax rule namespace-body
		public delegate bool namespace_body_Callback (SyntaxTreeCallbackReason reason, namespace_body.production_kind kind, namespace_body p_namespace_body);

		// event associated with syntax rule namespace-body
		public event namespace_body_Callback namespace_body_Event;

		// event trigger associated with syntax rule namespace-body
		public bool Raise_namespace_body_Event (SyntaxTreeCallbackReason reason, namespace_body.production_kind kind, namespace_body p_namespace_body)
		{
			bool? status = namespace_body_Event?.Invoke (reason, kind, p_namespace_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-body
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-body
		//

		public void Traverse (namespace_body p_namespace_body)
		{
			if (p_namespace_body.isLocked())
				return;
			p_namespace_body.dolock();
			namespace_body.production_kind kind = (namespace_body.production_kind) p_namespace_body.kind;
			p_namespace_body.turn_reset ();
			if (Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_namespace_body))
			switch (kind)
			{
				case namespace_body.production_kind.g_namespace_body_1:
					// traverse syntax tree node associated with production
					// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

					if (Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_body))
						Traverse (p_namespace_body.m_extern_alias_directives_optional);
					p_namespace_body.turn_inc ();
					if (Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_body))
						Traverse (p_namespace_body.m_using_directives_optional);
					p_namespace_body.turn_inc ();
					if (Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_body))
						Traverse (p_namespace_body.m_namespace_member_declarations_optional);
					p_namespace_body.turn_inc ();
					Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_body);
				break;
			}
			Raise_namespace_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_namespace_body);
			p_namespace_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-body
		//

		public void TraverseCommon (namespace_body p_namespace_body)
		{
			namespace_body.production_kind kind = (namespace_body.production_kind) p_namespace_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_namespace_body))
			switch (kind)
			{
				case namespace_body.production_kind.g_namespace_body_1:
					// traverse syntax tree node associated with production
					// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

						TraverseCommon (p_namespace_body.m_lcb);
						TraverseCommon (p_namespace_body.m_extern_alias_directives_optional);
						TraverseCommon (p_namespace_body.m_using_directives_optional);
						TraverseCommon (p_namespace_body.m_namespace_member_declarations_optional);
						TraverseCommon (p_namespace_body.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_namespace_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-body

		//
		// create syntax tree node associated with production
		// namespace-body: '{' extern-alias-directives-optional using-directives-optional namespace-member-declarations-optional '}'

		//

		public namespace_body namespace_body_1 (SyntaxTreeToken p_token, extern_alias_directives_optional p_extern_alias_directives_optional, using_directives_optional p_using_directives_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional, SyntaxTreeToken p_token_1)
		{
			namespace_body p_namespace_body_ref = new namespace_body(p_token, p_extern_alias_directives_optional, p_using_directives_optional, p_namespace_member_declarations_optional, p_token_1);
			p_token.parent = p_namespace_body_ref;
			p_extern_alias_directives_optional.parent = p_namespace_body_ref;
			p_using_directives_optional.parent = p_namespace_body_ref;
			p_namespace_member_declarations_optional.parent = p_namespace_body_ref;
			p_token_1.parent = p_namespace_body_ref;
			Raise_namespace_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_body.production_kind.g_namespace_body_1, p_namespace_body_ref);
			return p_namespace_body_ref;
		}
		#endregion
	};
}
