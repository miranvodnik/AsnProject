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
	// class associated with syntax rule null-conditional-element-access
	//

	[DataContract]
	public class	null_conditional_element_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule null-conditional-element-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule null-conditional-element-access
		{
			g_null_conditional_element_access_1 = 1,	// primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

		};
		#endregion
		#region production markers associated with the syntax rule null-conditional-element-access

		// markers associated with production: null-conditional-element-access -> primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

		public enum production_marker_1 : ushort
		{
			m_primary_no_array_creation_expression,
			m_argument_list,
			m_dependent_access_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule null-conditional-element-access

		// Constructor declaration(s) associated with production(s) of syntax rule null-conditional-element-access

		//
		// Constructor associated with the following production(s)
		// null-conditional-element-access -> primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

		//

		public null_conditional_element_access (primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2, dependent_access_list_optional p_dependent_access_list_optional) : base ((uint) ProductionID._null_conditional_element_access_ID, (uint) production_kind.g_null_conditional_element_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
			children[1] = m_aif_op = p_token;
			children[2] = m_lab = p_token_1;
			children[3] = m_argument_list = p_argument_list;
			children[4] = m_rab = p_token_2;
			children[5] = m_dependent_access_list_optional = p_dependent_access_list_optional;
		}

		public null_conditional_element_access () { }

		// Copy constructor

		public null_conditional_element_access (null_conditional_element_access p_null_conditional_element_access) : base (p_null_conditional_element_access.id, p_null_conditional_element_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_null_conditional_element_access.appInfo;
			switch ((production_kind) p_null_conditional_element_access.kind)
			{
				case production_kind.g_null_conditional_element_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_primary_no_array_creation_expression = (p_null_conditional_element_access.m_primary_no_array_creation_expression != null) ? new primary_no_array_creation_expression (p_null_conditional_element_access.m_primary_no_array_creation_expression) : null) != null) m_primary_no_array_creation_expression.parent = this;
					if ((children [1] = m_aif_op = (p_null_conditional_element_access.m_aif_op != null) ? new SyntaxTreeToken (p_null_conditional_element_access.m_aif_op) : null) != null) m_aif_op.parent = this;
					if ((children [2] = m_lab = (p_null_conditional_element_access.m_lab != null) ? new SyntaxTreeToken (p_null_conditional_element_access.m_lab) : null) != null) m_lab.parent = this;
					if ((children [3] = m_argument_list = (p_null_conditional_element_access.m_argument_list != null) ? new argument_list (p_null_conditional_element_access.m_argument_list) : null) != null) m_argument_list.parent = this;
					if ((children [4] = m_rab = (p_null_conditional_element_access.m_rab != null) ? new SyntaxTreeToken (p_null_conditional_element_access.m_rab) : null) != null) m_rab.parent = this;
					if ((children [5] = m_dependent_access_list_optional = (p_null_conditional_element_access.m_dependent_access_list_optional != null) ? new dependent_access_list_optional (p_null_conditional_element_access.m_dependent_access_list_optional) : null) != null) m_dependent_access_list_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "null_conditional_element_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new null_conditional_element_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_no_array_creation_expression?.Dispose ();
			m_aif_op?.Dispose ();
			m_lab?.Dispose ();
			m_argument_list?.Dispose ();
			m_rab?.Dispose ();
			m_dependent_access_list_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule null-conditional-element-access

		// Content changing function(s) associated with production(s) of syntax rule null-conditional-element-access

		//
		// Content changing function associated with following production(s)
		// null-conditional-element-access -> primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

		//

		public void change(primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2, dependent_access_list_optional p_dependent_access_list_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_null_conditional_element_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_primary_no_array_creation_expression = p_primary_no_array_creation_expression;
			children [1] = m_aif_op = p_token;
			children [2] = m_lab = p_token_1;
			children [3] = m_argument_list = p_argument_list;
			children [4] = m_rab = p_token_2;
			children [5] = m_dependent_access_list_optional = p_dependent_access_list_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule null-conditional-element-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_no_array_creation_expression != null) && m_primary_no_array_creation_expression.checkInclusion (element) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_argument_list != null) && m_argument_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_dependent_access_list_optional != null) && m_dependent_access_list_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule null-conditional-element-access

		//
		// emit production tree node associated with any production of syntax rule null-conditional-element-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_null_conditional_element_access_1:
					// emit syntax tree node associated with production
					// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

					s += m_primary_no_array_creation_expression.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
					s += " ";
					s += m_dependent_access_list_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule null-conditional-element-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "null_conditional_element_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_null_conditional_element_access_1:
					// emit syntax tree node associated with production
					// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

					s += m_primary_no_array_creation_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
					s += ' ';
					s += m_dependent_access_list_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule null-conditional-element-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-element-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			null_conditional_element_access.production_kind kind = (null_conditional_element_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case null_conditional_element_access.production_kind.g_null_conditional_element_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

						m_primary_no_array_creation_expression.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_argument_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
						m_dependent_access_list_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_no_array_creation_expression?.reparent (this);
			m_aif_op?.reparent (this);
			m_lab?.reparent (this);
			m_argument_list?.reparent (this);
			m_rab?.reparent (this);
			m_dependent_access_list_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule null-conditional-element-access
		//

		public void _init ()
		{
			m_primary_no_array_creation_expression = null;
			m_aif_op = null;
			m_lab = null;
			m_argument_list = null;
			m_rab = null;
			m_dependent_access_list_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule null-conditional-element-access

		// counter of all nodes associated with syntax rule null-conditional-element-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule null-conditional-element-access
		[DataMember (Name = "m_primary_no_array_creation_expression")] public primary_no_array_creation_expression m_primary_no_array_creation_expression { get; private set; }
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_argument_list")] public argument_list m_argument_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_dependent_access_list_optional")] public dependent_access_list_optional m_dependent_access_list_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule null-conditional-element-access

		// delegate function (callback) prototype associated with syntax rule null-conditional-element-access
		public delegate bool null_conditional_element_access_Callback (SyntaxTreeCallbackReason reason, null_conditional_element_access.production_kind kind, null_conditional_element_access p_null_conditional_element_access);

		// event associated with syntax rule null-conditional-element-access
		public event null_conditional_element_access_Callback null_conditional_element_access_Event;

		// event trigger associated with syntax rule null-conditional-element-access
		public bool Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason reason, null_conditional_element_access.production_kind kind, null_conditional_element_access p_null_conditional_element_access)
		{
			bool? status = null_conditional_element_access_Event?.Invoke (reason, kind, p_null_conditional_element_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule null-conditional-element-access
		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-element-access
		//

		public void Traverse (null_conditional_element_access p_null_conditional_element_access)
		{
			if (p_null_conditional_element_access.isLocked())
				return;
			p_null_conditional_element_access.dolock();
			null_conditional_element_access.production_kind kind = (null_conditional_element_access.production_kind) p_null_conditional_element_access.kind;
			p_null_conditional_element_access.turn_reset ();
			if (Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_null_conditional_element_access))
			switch (kind)
			{
				case null_conditional_element_access.production_kind.g_null_conditional_element_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

					if (Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_element_access))
						Traverse (p_null_conditional_element_access.m_primary_no_array_creation_expression);
					p_null_conditional_element_access.turn_inc ();
					if (Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_element_access))
						Traverse (p_null_conditional_element_access.m_argument_list);
					p_null_conditional_element_access.turn_inc ();
					if (Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_element_access))
						Traverse (p_null_conditional_element_access.m_dependent_access_list_optional);
					p_null_conditional_element_access.turn_inc ();
					Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_null_conditional_element_access);
				break;
			}
			Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_null_conditional_element_access);
			p_null_conditional_element_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule null-conditional-element-access
		//

		public void TraverseCommon (null_conditional_element_access p_null_conditional_element_access)
		{
			null_conditional_element_access.production_kind kind = (null_conditional_element_access.production_kind) p_null_conditional_element_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_null_conditional_element_access))
			switch (kind)
			{
				case null_conditional_element_access.production_kind.g_null_conditional_element_access_1:
					// traverse syntax tree node associated with production
					// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

						TraverseCommon (p_null_conditional_element_access.m_primary_no_array_creation_expression);
						TraverseCommon (p_null_conditional_element_access.m_aif_op);
						TraverseCommon (p_null_conditional_element_access.m_lab);
						TraverseCommon (p_null_conditional_element_access.m_argument_list);
						TraverseCommon (p_null_conditional_element_access.m_rab);
						TraverseCommon (p_null_conditional_element_access.m_dependent_access_list_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_null_conditional_element_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule null-conditional-element-access

		//
		// create syntax tree node associated with production
		// null-conditional-element-access: primary-no-array-creation-expression '?' '[' argument-list ']' dependent-access-list-optional

		//

		public null_conditional_element_access null_conditional_element_access_1 (primary_no_array_creation_expression p_primary_no_array_creation_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2, dependent_access_list_optional p_dependent_access_list_optional)
		{
			null_conditional_element_access p_null_conditional_element_access_ref = new null_conditional_element_access(p_primary_no_array_creation_expression, p_token, p_token_1, p_argument_list, p_token_2, p_dependent_access_list_optional);
			p_primary_no_array_creation_expression.parent = p_null_conditional_element_access_ref;
			p_token.parent = p_null_conditional_element_access_ref;
			p_token_1.parent = p_null_conditional_element_access_ref;
			p_argument_list.parent = p_null_conditional_element_access_ref;
			p_token_2.parent = p_null_conditional_element_access_ref;
			p_dependent_access_list_optional.parent = p_null_conditional_element_access_ref;
			Raise_null_conditional_element_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, null_conditional_element_access.production_kind.g_null_conditional_element_access_1, p_null_conditional_element_access_ref);
			return p_null_conditional_element_access_ref;
		}
		#endregion
	};
}
