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
	// class associated with syntax rule null-conditional-member-access
	//

	[DataContract]
	public class	null_conditional_member_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule null-conditional-member-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule null-conditional-member-access
		{
			g_null_conditional_member_access_1 = 1,	// primary-expression '?' '.' simple-name dependent-access-list-optional

		};
		#endregion
		#region production markers associated with the syntax rule null-conditional-member-access

		// markers associated with production: null-conditional-member-access -> primary-expression '?' '.' simple-name dependent-access-list-optional

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			m_simple_name,
			m_dependent_access_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule null-conditional-member-access

		// Constructor declaration(s) associated with production(s) of syntax rule null-conditional-member-access

		//
		// Constructor associated with the following production(s)
		// null-conditional-member-access -> primary-expression '?' '.' simple-name dependent-access-list-optional

		//

		public null_conditional_member_access (primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name, dependent_access_list_optional p_dependent_access_list_optional) : base ((uint) ProductionID._null_conditional_member_access_ID, (uint) production_kind.g_null_conditional_member_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_primary_expression = p_primary_expression;
			children[1] = m_aif_op = p_token;
			children[2] = m_dot = p_token_1;
			children[3] = m_simple_name = p_simple_name;
			children[4] = m_dependent_access_list_optional = p_dependent_access_list_optional;
		}

		public null_conditional_member_access () { }

		// Copy constructor

		public null_conditional_member_access (null_conditional_member_access p_null_conditional_member_access) : base (p_null_conditional_member_access.id, p_null_conditional_member_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_null_conditional_member_access.appInfo;
			switch ((production_kind) p_null_conditional_member_access.kind)
			{
				case production_kind.g_null_conditional_member_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_primary_expression = (p_null_conditional_member_access.m_primary_expression != null) ? new primary_expression (p_null_conditional_member_access.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					if ((children [1] = m_aif_op = (p_null_conditional_member_access.m_aif_op != null) ? new SyntaxTreeToken (p_null_conditional_member_access.m_aif_op) : null) != null) m_aif_op.parent = this;
					if ((children [2] = m_dot = (p_null_conditional_member_access.m_dot != null) ? new SyntaxTreeToken (p_null_conditional_member_access.m_dot) : null) != null) m_dot.parent = this;
					if ((children [3] = m_simple_name = (p_null_conditional_member_access.m_simple_name != null) ? new simple_name (p_null_conditional_member_access.m_simple_name) : null) != null) m_simple_name.parent = this;
					if ((children [4] = m_dependent_access_list_optional = (p_null_conditional_member_access.m_dependent_access_list_optional != null) ? new dependent_access_list_optional (p_null_conditional_member_access.m_dependent_access_list_optional) : null) != null) m_dependent_access_list_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "null_conditional_member_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new null_conditional_member_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_aif_op?.Dispose ();
			m_dot?.Dispose ();
			m_simple_name?.Dispose ();
			m_dependent_access_list_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule null-conditional-member-access

		// Content changing function(s) associated with production(s) of syntax rule null-conditional-member-access

		//
		// Content changing function associated with following production(s)
		// null-conditional-member-access -> primary-expression '?' '.' simple-name dependent-access-list-optional

		//

		public void change(primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name, dependent_access_list_optional p_dependent_access_list_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_conditional_member_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_primary_expression = p_primary_expression;
			children [1] = m_aif_op = p_token;
			children [2] = m_dot = p_token_1;
			children [3] = m_simple_name = p_simple_name;
			children [4] = m_dependent_access_list_optional = p_dependent_access_list_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule null-conditional-member-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_dependent_access_list_optional != null) && m_dependent_access_list_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule null-conditional-member-access

		//
		// emit production tree node associated with any production of syntax rule null-conditional-member-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_null_conditional_member_access_1:
					// emit syntax tree node associated with production
					// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

					s += m_primary_expression.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
					s += " ";
					s += m_dependent_access_list_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule null-conditional-member-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "null_conditional_member_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_null_conditional_member_access_1:
					// emit syntax tree node associated with production
					// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

					s += m_primary_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
					s += ' ';
					s += "dot";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_dependent_access_list_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule null-conditional-member-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-member-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			null_conditional_member_access.production_kind kind = (null_conditional_member_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case null_conditional_member_access.production_kind.g_null_conditional_member_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

						m_primary_expression.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
						m_dependent_access_list_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_aif_op?.reparent (this);
			m_dot?.reparent (this);
			m_simple_name?.reparent (this);
			m_dependent_access_list_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule null-conditional-member-access
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_aif_op = null;
			m_dot = null;
			m_simple_name = null;
			m_dependent_access_list_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule null-conditional-member-access

		// counter of all nodes associated with syntax rule null-conditional-member-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule null-conditional-member-access
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_dependent_access_list_optional")] public dependent_access_list_optional m_dependent_access_list_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule null-conditional-member-access

		// delegate function (callback) prototype associated with syntax rule null-conditional-member-access
		public delegate bool null_conditional_member_access_Callback (SyntaxTreeCallbackReason reason, null_conditional_member_access.production_kind kind, null_conditional_member_access p_null_conditional_member_access);

		// event associated with syntax rule null-conditional-member-access
		public event null_conditional_member_access_Callback null_conditional_member_access_Event;

		// event trigger associated with syntax rule null-conditional-member-access
		public bool Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason reason, null_conditional_member_access.production_kind kind, null_conditional_member_access p_null_conditional_member_access)
		{
			bool? status = null_conditional_member_access_Event?.Invoke (reason, kind, p_null_conditional_member_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule null-conditional-member-access
		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-member-access
		//

		public void Traverse (null_conditional_member_access p_null_conditional_member_access)
		{
			if (p_null_conditional_member_access.isLocked())
				return;
			p_null_conditional_member_access.dolock();
			null_conditional_member_access.production_kind kind = (null_conditional_member_access.production_kind) p_null_conditional_member_access.kind;
			p_null_conditional_member_access.turn_reset ();
			if (Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_null_conditional_member_access))
			switch (kind)
			{
				case null_conditional_member_access.production_kind.g_null_conditional_member_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

					if (Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_member_access))
						Traverse (p_null_conditional_member_access.m_primary_expression);
					p_null_conditional_member_access.turn_inc ();
					if (Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_member_access))
						Traverse (p_null_conditional_member_access.m_simple_name);
					p_null_conditional_member_access.turn_inc ();
					if (Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_member_access))
						Traverse (p_null_conditional_member_access.m_dependent_access_list_optional);
					p_null_conditional_member_access.turn_inc ();
					Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_member_access);
				break;
			}
			Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_null_conditional_member_access);
			p_null_conditional_member_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-member-access
		//

		public void TraverseCommon (null_conditional_member_access p_null_conditional_member_access)
		{
			null_conditional_member_access.production_kind kind = (null_conditional_member_access.production_kind) p_null_conditional_member_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_null_conditional_member_access))
			switch (kind)
			{
				case null_conditional_member_access.production_kind.g_null_conditional_member_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

						TraverseCommon (p_null_conditional_member_access.m_primary_expression);
						TraverseCommon (p_null_conditional_member_access.m_aif_op);
						TraverseCommon (p_null_conditional_member_access.m_dot);
						TraverseCommon (p_null_conditional_member_access.m_simple_name);
						TraverseCommon (p_null_conditional_member_access.m_dependent_access_list_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_null_conditional_member_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule null-conditional-member-access

		//
		// create syntax tree node associated with production
		// null-conditional-member-access: primary-expression '?' '.' simple-name dependent-access-list-optional

		//

		public null_conditional_member_access null_conditional_member_access_1 (primary_expression p_primary_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name, dependent_access_list_optional p_dependent_access_list_optional)
		{
			null_conditional_member_access p_null_conditional_member_access_ref = new null_conditional_member_access(p_primary_expression, p_token, p_token_1, p_simple_name, p_dependent_access_list_optional);
			p_primary_expression.parent = p_null_conditional_member_access_ref;
			p_token.parent = p_null_conditional_member_access_ref;
			p_token_1.parent = p_null_conditional_member_access_ref;
			p_simple_name.parent = p_null_conditional_member_access_ref;
			p_dependent_access_list_optional.parent = p_null_conditional_member_access_ref;
			Raise_null_conditional_member_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_conditional_member_access.production_kind.g_null_conditional_member_access_1, p_null_conditional_member_access_ref);
			return p_null_conditional_member_access_ref;
		}
		#endregion
	};
}
