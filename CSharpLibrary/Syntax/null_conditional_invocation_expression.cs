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
	// class associated with syntax rule null-conditional-invocation-expression
	//

	[DataContract]
	public class	null_conditional_invocation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule null-conditional-invocation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule null-conditional-invocation-expression
		{
			g_null_conditional_invocation_expression_1 = 1,	// null-conditional-member-access '(' argument-list-optional ')'

			g_null_conditional_invocation_expression_2 = 2,	// null-conditional-element-access '(' argument-list-optional ')'

		};
		#endregion
		#region production markers associated with the syntax rule null-conditional-invocation-expression

		// markers associated with production: null-conditional-invocation-expression -> null-conditional-member-access '(' argument-list-optional ')'

		public enum production_marker_1 : ushort
		{
			m_null_conditional_member_access,
			m_argument_list_optional,
			final
		};

		// markers associated with production: null-conditional-invocation-expression -> null-conditional-element-access '(' argument-list-optional ')'

		public enum production_marker_2 : ushort
		{
			m_null_conditional_element_access,
			m_argument_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule null-conditional-invocation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule null-conditional-invocation-expression

		//
		// Constructor associated with the following production(s)
		// null-conditional-invocation-expression -> null-conditional-member-access '(' argument-list-optional ')'

		//

		public null_conditional_invocation_expression (null_conditional_member_access p_null_conditional_member_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._null_conditional_invocation_expression_ID, (uint) production_kind.g_null_conditional_invocation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_null_conditional_member_access = p_null_conditional_member_access;
			children[1] = m_lrb = p_token;
			children[2] = m_argument_list_optional = p_argument_list_optional;
			children[3] = m_rrb = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// null-conditional-invocation-expression -> null-conditional-element-access '(' argument-list-optional ')'

		//

		public null_conditional_invocation_expression (null_conditional_element_access p_null_conditional_element_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._null_conditional_invocation_expression_ID, (uint) production_kind.g_null_conditional_invocation_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_null_conditional_element_access = p_null_conditional_element_access;
			children[1] = m_lrb = p_token;
			children[2] = m_argument_list_optional = p_argument_list_optional;
			children[3] = m_rrb = p_token_1;
		}

		public null_conditional_invocation_expression () { }

		// Copy constructor

		public null_conditional_invocation_expression (null_conditional_invocation_expression p_null_conditional_invocation_expression) : base (p_null_conditional_invocation_expression.id, p_null_conditional_invocation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_null_conditional_invocation_expression.appInfo;
			switch ((production_kind) p_null_conditional_invocation_expression.kind)
			{
				case production_kind.g_null_conditional_invocation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_null_conditional_member_access = (p_null_conditional_invocation_expression.m_null_conditional_member_access != null) ? new null_conditional_member_access (p_null_conditional_invocation_expression.m_null_conditional_member_access) : null) != null) m_null_conditional_member_access.parent = this;
					if ((children [1] = m_lrb = (p_null_conditional_invocation_expression.m_lrb != null) ? new SyntaxTreeToken (p_null_conditional_invocation_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_argument_list_optional = (p_null_conditional_invocation_expression.m_argument_list_optional != null) ? new argument_list_optional (p_null_conditional_invocation_expression.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [3] = m_rrb = (p_null_conditional_invocation_expression.m_rrb != null) ? new SyntaxTreeToken (p_null_conditional_invocation_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_null_conditional_invocation_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_null_conditional_element_access = (p_null_conditional_invocation_expression.m_null_conditional_element_access != null) ? new null_conditional_element_access (p_null_conditional_invocation_expression.m_null_conditional_element_access) : null) != null) m_null_conditional_element_access.parent = this;
					if ((children [1] = m_lrb = (p_null_conditional_invocation_expression.m_lrb != null) ? new SyntaxTreeToken (p_null_conditional_invocation_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_argument_list_optional = (p_null_conditional_invocation_expression.m_argument_list_optional != null) ? new argument_list_optional (p_null_conditional_invocation_expression.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [3] = m_rrb = (p_null_conditional_invocation_expression.m_rrb != null) ? new SyntaxTreeToken (p_null_conditional_invocation_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "null_conditional_invocation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new null_conditional_invocation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_null_conditional_member_access?.Dispose ();
			m_lrb?.Dispose ();
			m_argument_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_null_conditional_element_access?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule null-conditional-invocation-expression

		// Content changing function(s) associated with production(s) of syntax rule null-conditional-invocation-expression

		//
		// Content changing function associated with following production(s)
		// null-conditional-invocation-expression -> null-conditional-member-access '(' argument-list-optional ')'

		//

		public void change(null_conditional_member_access p_null_conditional_member_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_conditional_invocation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_null_conditional_member_access = p_null_conditional_member_access;
			children [1] = m_lrb = p_token;
			children [2] = m_argument_list_optional = p_argument_list_optional;
			children [3] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// null-conditional-invocation-expression -> null-conditional-element-access '(' argument-list-optional ')'

		//

		public void change(null_conditional_element_access p_null_conditional_element_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_conditional_invocation_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_null_conditional_element_access = p_null_conditional_element_access;
			children [1] = m_lrb = p_token;
			children [2] = m_argument_list_optional = p_argument_list_optional;
			children [3] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule null-conditional-invocation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_null_conditional_member_access != null) && m_null_conditional_member_access.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_argument_list_optional != null) && m_argument_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_null_conditional_element_access != null) && m_null_conditional_element_access.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule null-conditional-invocation-expression

		//
		// emit production tree node associated with any production of syntax rule null-conditional-invocation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_null_conditional_invocation_expression_1:
					// emit syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

					s += m_null_conditional_member_access.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_null_conditional_invocation_expression_2:
					// emit syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

					s += m_null_conditional_element_access.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule null-conditional-invocation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "null_conditional_invocation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_null_conditional_invocation_expression_1:
					// emit syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

					s += m_null_conditional_member_access.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_null_conditional_invocation_expression_2:
					// emit syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

					s += m_null_conditional_element_access.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule null-conditional-invocation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-invocation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			null_conditional_invocation_expression.production_kind kind = (null_conditional_invocation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_1:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

						m_null_conditional_member_access.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_2:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

						m_null_conditional_element_access.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_null_conditional_member_access?.reparent (this);
			m_lrb?.reparent (this);
			m_argument_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_null_conditional_element_access?.reparent (this);
		}

		//
		// initialize object associated with syntax rule null-conditional-invocation-expression
		//

		public void _init ()
		{
			m_null_conditional_member_access = null;
			m_lrb = null;
			m_argument_list_optional = null;
			m_rrb = null;
			m_null_conditional_element_access = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule null-conditional-invocation-expression

		// counter of all nodes associated with syntax rule null-conditional-invocation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule null-conditional-invocation-expression
		[DataMember (Name = "m_null_conditional_member_access")] public null_conditional_member_access m_null_conditional_member_access { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_argument_list_optional")] public argument_list_optional m_argument_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_null_conditional_element_access")] public null_conditional_element_access m_null_conditional_element_access { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule null-conditional-invocation-expression

		// delegate function (callback) prototype associated with syntax rule null-conditional-invocation-expression
		public delegate bool null_conditional_invocation_expression_Callback (SyntaxTreeCallbackReason reason, null_conditional_invocation_expression.production_kind kind, null_conditional_invocation_expression p_null_conditional_invocation_expression);

		// event associated with syntax rule null-conditional-invocation-expression
		public event null_conditional_invocation_expression_Callback null_conditional_invocation_expression_Event;

		// event trigger associated with syntax rule null-conditional-invocation-expression
		public bool Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason reason, null_conditional_invocation_expression.production_kind kind, null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			bool? status = null_conditional_invocation_expression_Event?.Invoke (reason, kind, p_null_conditional_invocation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule null-conditional-invocation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-invocation-expression
		//

		public void Traverse (null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			if (p_null_conditional_invocation_expression.isLocked())
				return;
			p_null_conditional_invocation_expression.dolock();
			null_conditional_invocation_expression.production_kind kind = (null_conditional_invocation_expression.production_kind) p_null_conditional_invocation_expression.kind;
			p_null_conditional_invocation_expression.turn_reset ();
			if (Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_null_conditional_invocation_expression))
			switch (kind)
			{
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_1:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

					if (Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression))
						Traverse (p_null_conditional_invocation_expression.m_null_conditional_member_access);
					p_null_conditional_invocation_expression.turn_inc ();
					if (Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression))
						Traverse (p_null_conditional_invocation_expression.m_argument_list_optional);
					p_null_conditional_invocation_expression.turn_inc ();
					Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression);
				break;
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_2:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

					if (Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression))
						Traverse (p_null_conditional_invocation_expression.m_null_conditional_element_access);
					p_null_conditional_invocation_expression.turn_inc ();
					if (Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression))
						Traverse (p_null_conditional_invocation_expression.m_argument_list_optional);
					p_null_conditional_invocation_expression.turn_inc ();
					Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_invocation_expression);
				break;
			}
			Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_null_conditional_invocation_expression);
			p_null_conditional_invocation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-invocation-expression
		//

		public void TraverseCommon (null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			null_conditional_invocation_expression.production_kind kind = (null_conditional_invocation_expression.production_kind) p_null_conditional_invocation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_null_conditional_invocation_expression))
			switch (kind)
			{
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_1:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

						TraverseCommon (p_null_conditional_invocation_expression.m_null_conditional_member_access);
						TraverseCommon (p_null_conditional_invocation_expression.m_lrb);
						TraverseCommon (p_null_conditional_invocation_expression.m_argument_list_optional);
						TraverseCommon (p_null_conditional_invocation_expression.m_rrb);
				break;
				case null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_2:
					// traverse syntax tree node associated with production
					// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

						TraverseCommon (p_null_conditional_invocation_expression.m_null_conditional_element_access);
						TraverseCommon (p_null_conditional_invocation_expression.m_lrb);
						TraverseCommon (p_null_conditional_invocation_expression.m_argument_list_optional);
						TraverseCommon (p_null_conditional_invocation_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_null_conditional_invocation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule null-conditional-invocation-expression

		//
		// create syntax tree node associated with production
		// null-conditional-invocation-expression: null-conditional-member-access '(' argument-list-optional ')'

		//

		public null_conditional_invocation_expression null_conditional_invocation_expression_1 (null_conditional_member_access p_null_conditional_member_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			null_conditional_invocation_expression p_null_conditional_invocation_expression_ref = new null_conditional_invocation_expression(p_null_conditional_member_access, p_token, p_argument_list_optional, p_token_1);
			p_null_conditional_member_access.parent = p_null_conditional_invocation_expression_ref;
			p_token.parent = p_null_conditional_invocation_expression_ref;
			p_argument_list_optional.parent = p_null_conditional_invocation_expression_ref;
			p_token_1.parent = p_null_conditional_invocation_expression_ref;
			Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_1, p_null_conditional_invocation_expression_ref);
			return p_null_conditional_invocation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// null-conditional-invocation-expression: null-conditional-element-access '(' argument-list-optional ')'

		//

		public null_conditional_invocation_expression null_conditional_invocation_expression_2 (null_conditional_element_access p_null_conditional_element_access, SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			null_conditional_invocation_expression p_null_conditional_invocation_expression_ref = new null_conditional_invocation_expression(p_null_conditional_element_access, p_token, p_argument_list_optional, p_token_1);
			p_null_conditional_element_access.parent = p_null_conditional_invocation_expression_ref;
			p_token.parent = p_null_conditional_invocation_expression_ref;
			p_argument_list_optional.parent = p_null_conditional_invocation_expression_ref;
			p_token_1.parent = p_null_conditional_invocation_expression_ref;
			Raise_null_conditional_invocation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_conditional_invocation_expression.production_kind.g_null_conditional_invocation_expression_2, p_null_conditional_invocation_expression_ref);
			return p_null_conditional_invocation_expression_ref;
		}
		#endregion
	};
}
