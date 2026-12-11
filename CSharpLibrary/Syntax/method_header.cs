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
	// class associated with syntax rule method-header
	//

	[DataContract]
	public class	method_header : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule method-header
		public enum production_kind : ushort	// enumerated production(s) of syntax rule method-header
		{
			g_method_header_1 = 1,	// attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		};
		#endregion
		#region production markers associated with the syntax rule method-header

		// markers associated with production: method-header -> attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_method_modifiers_optional,
			m_partial_optional,
			m_ref_readonly_optional,
			m_return_type,
			m_member_name,
			m_type_parameter_list_optional,
			m_formal_parameter_list_optional,
			m_type_parameter_constraints_clauses_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule method-header

		// Constructor declaration(s) associated with production(s) of syntax rule method-header

		//
		// Constructor associated with the following production(s)
		// method-header -> attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public method_header (attributes_optional p_attributes_optional, method_modifiers_optional p_method_modifiers_optional, partial_optional p_partial_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, member_name p_member_name, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional) : base ((uint) ProductionID._method_header_ID, (uint) production_kind.g_method_header_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_method_modifiers_optional = p_method_modifiers_optional;
			children[2] = m_partial_optional = p_partial_optional;
			children[3] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[4] = m_return_type = p_return_type;
			children[5] = m_member_name = p_member_name;
			children[6] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children[7] = m_lrb = p_token;
			children[8] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children[9] = m_rrb = p_token_1;
			children[10] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
		}

		public method_header () { }

		// Copy constructor

		public method_header (method_header p_method_header) : base (p_method_header.id, p_method_header.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_method_header.appInfo;
			switch ((production_kind) p_method_header.kind)
			{
				case production_kind.g_method_header_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
					if ((children [0] = m_attributes_optional = (p_method_header.m_attributes_optional != null) ? new attributes_optional (p_method_header.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_method_modifiers_optional = (p_method_header.m_method_modifiers_optional != null) ? new method_modifiers_optional (p_method_header.m_method_modifiers_optional) : null) != null) m_method_modifiers_optional.parent = this;
					if ((children [2] = m_partial_optional = (p_method_header.m_partial_optional != null) ? new partial_optional (p_method_header.m_partial_optional) : null) != null) m_partial_optional.parent = this;
					if ((children [3] = m_ref_readonly_optional = (p_method_header.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_method_header.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [4] = m_return_type = (p_method_header.m_return_type != null) ? new return_type (p_method_header.m_return_type) : null) != null) m_return_type.parent = this;
					if ((children [5] = m_member_name = (p_method_header.m_member_name != null) ? new member_name (p_method_header.m_member_name) : null) != null) m_member_name.parent = this;
					if ((children [6] = m_type_parameter_list_optional = (p_method_header.m_type_parameter_list_optional != null) ? new type_parameter_list_optional (p_method_header.m_type_parameter_list_optional) : null) != null) m_type_parameter_list_optional.parent = this;
					if ((children [7] = m_lrb = (p_method_header.m_lrb != null) ? new SyntaxTreeToken (p_method_header.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [8] = m_formal_parameter_list_optional = (p_method_header.m_formal_parameter_list_optional != null) ? new formal_parameter_list_optional (p_method_header.m_formal_parameter_list_optional) : null) != null) m_formal_parameter_list_optional.parent = this;
					if ((children [9] = m_rrb = (p_method_header.m_rrb != null) ? new SyntaxTreeToken (p_method_header.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [10] = m_type_parameter_constraints_clauses_optional = (p_method_header.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_method_header.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "method_header" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new method_header (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_method_modifiers_optional?.Dispose ();
			m_partial_optional?.Dispose ();
			m_ref_readonly_optional?.Dispose ();
			m_return_type?.Dispose ();
			m_member_name?.Dispose ();
			m_type_parameter_list_optional?.Dispose ();
			m_lrb?.Dispose ();
			m_formal_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule method-header

		// Content changing function(s) associated with production(s) of syntax rule method-header

		//
		// Content changing function associated with following production(s)
		// method-header -> attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public void change(attributes_optional p_attributes_optional, method_modifiers_optional p_method_modifiers_optional, partial_optional p_partial_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, member_name p_member_name, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_header_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_method_modifiers_optional = p_method_modifiers_optional;
			children [2] = m_partial_optional = p_partial_optional;
			children [3] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [4] = m_return_type = p_return_type;
			children [5] = m_member_name = p_member_name;
			children [6] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children [7] = m_lrb = p_token;
			children [8] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children [9] = m_rrb = p_token_1;
			children [10] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule method-header
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_method_modifiers_optional != null) && m_method_modifiers_optional.checkInclusion (element) ||
				(m_partial_optional != null) && m_partial_optional.checkInclusion (element) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_return_type != null) && m_return_type.checkInclusion (element) ||
				(m_member_name != null) && m_member_name.checkInclusion (element) ||
				(m_type_parameter_list_optional != null) && m_type_parameter_list_optional.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_formal_parameter_list_optional != null) && m_formal_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule method-header

		//
		// emit production tree node associated with any production of syntax rule method-header
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_method_header_1:
					// emit syntax tree node associated with production
					// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_method_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_partial_optional.Emit (depth - 1);
					s += " ";
					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_return_type.Emit (depth - 1);
					s += " ";
					s += m_member_name.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_constraints_clauses_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule method-header
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "method_header (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_method_header_1:
					// emit syntax tree node associated with production
					// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_method_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_partial_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_return_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_member_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_formal_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_type_parameter_constraints_clauses_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule method-header

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule method-header with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			method_header.production_kind kind = (method_header.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case method_header.production_kind.g_method_header_1:
					// traverse syntax tree node associated with production
					// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

						m_attributes_optional.Visit (visitor, appData);
						m_method_modifiers_optional.Visit (visitor, appData);
						m_partial_optional.Visit (visitor, appData);
						m_ref_readonly_optional.Visit (visitor, appData);
						m_return_type.Visit (visitor, appData);
						m_member_name.Visit (visitor, appData);
						m_type_parameter_list_optional.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_formal_parameter_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_type_parameter_constraints_clauses_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_method_modifiers_optional?.reparent (this);
			m_partial_optional?.reparent (this);
			m_ref_readonly_optional?.reparent (this);
			m_return_type?.reparent (this);
			m_member_name?.reparent (this);
			m_type_parameter_list_optional?.reparent (this);
			m_lrb?.reparent (this);
			m_formal_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule method-header
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_method_modifiers_optional = null;
			m_partial_optional = null;
			m_ref_readonly_optional = null;
			m_return_type = null;
			m_member_name = null;
			m_type_parameter_list_optional = null;
			m_lrb = null;
			m_formal_parameter_list_optional = null;
			m_rrb = null;
			m_type_parameter_constraints_clauses_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule method-header

		// counter of all nodes associated with syntax rule method-header
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule method-header
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_method_modifiers_optional")] public method_modifiers_optional m_method_modifiers_optional { get; private set; }
		[DataMember (Name = "m_partial_optional")] public partial_optional m_partial_optional { get; private set; }
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_return_type")] public return_type m_return_type { get; private set; }
		[DataMember (Name = "m_member_name")] public member_name m_member_name { get; private set; }
		[DataMember (Name = "m_type_parameter_list_optional")] public type_parameter_list_optional m_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_formal_parameter_list_optional")] public formal_parameter_list_optional m_formal_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule method-header

		// delegate function (callback) prototype associated with syntax rule method-header
		public delegate bool method_header_Callback (SyntaxTreeCallbackReason reason, method_header.production_kind kind, method_header p_method_header);

		// event associated with syntax rule method-header
		public event method_header_Callback method_header_Event;

		// event trigger associated with syntax rule method-header
		public bool Raise_method_header_Event (SyntaxTreeCallbackReason reason, method_header.production_kind kind, method_header p_method_header)
		{
			bool? status = method_header_Event?.Invoke (reason, kind, p_method_header);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule method-header
		//
		// traverse syntax tree node associated with any production of syntax rule method-header
		//

		public void Traverse (method_header p_method_header)
		{
			if (p_method_header.isLocked())
				return;
			p_method_header.dolock();
			method_header.production_kind kind = (method_header.production_kind) p_method_header.kind;
			p_method_header.turn_reset ();
			if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_method_header))
			switch (kind)
			{
				case method_header.production_kind.g_method_header_1:
					// traverse syntax tree node associated with production
					// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_attributes_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_method_modifiers_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_partial_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_ref_readonly_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_return_type);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_member_name);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_type_parameter_list_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_formal_parameter_list_optional);
					p_method_header.turn_inc ();
					if (Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header))
						Traverse (p_method_header.m_type_parameter_constraints_clauses_optional);
					p_method_header.turn_inc ();
					Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_header);
				break;
			}
			Raise_method_header_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_method_header);
			p_method_header.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule method-header
		//

		public void TraverseCommon (method_header p_method_header)
		{
			method_header.production_kind kind = (method_header.production_kind) p_method_header.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_method_header))
			switch (kind)
			{
				case method_header.production_kind.g_method_header_1:
					// traverse syntax tree node associated with production
					// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

						TraverseCommon (p_method_header.m_attributes_optional);
						TraverseCommon (p_method_header.m_method_modifiers_optional);
						TraverseCommon (p_method_header.m_partial_optional);
						TraverseCommon (p_method_header.m_ref_readonly_optional);
						TraverseCommon (p_method_header.m_return_type);
						TraverseCommon (p_method_header.m_member_name);
						TraverseCommon (p_method_header.m_type_parameter_list_optional);
						TraverseCommon (p_method_header.m_lrb);
						TraverseCommon (p_method_header.m_formal_parameter_list_optional);
						TraverseCommon (p_method_header.m_rrb);
						TraverseCommon (p_method_header.m_type_parameter_constraints_clauses_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_method_header);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule method-header

		//
		// create syntax tree node associated with production
		// method-header: attributes-optional method-modifiers-optional partial-optional ref-readonly-optional return-type member-name type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public method_header method_header_1 (attributes_optional p_attributes_optional, method_modifiers_optional p_method_modifiers_optional, partial_optional p_partial_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, member_name p_member_name, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			method_header p_method_header_ref = new method_header(p_attributes_optional, p_method_modifiers_optional, p_partial_optional, p_ref_readonly_optional, p_return_type, p_member_name, p_type_parameter_list_optional, p_token, p_formal_parameter_list_optional, p_token_1, p_type_parameter_constraints_clauses_optional);
			p_attributes_optional.parent = p_method_header_ref;
			p_method_modifiers_optional.parent = p_method_header_ref;
			p_partial_optional.parent = p_method_header_ref;
			p_ref_readonly_optional.parent = p_method_header_ref;
			p_return_type.parent = p_method_header_ref;
			p_member_name.parent = p_method_header_ref;
			p_type_parameter_list_optional.parent = p_method_header_ref;
			p_token.parent = p_method_header_ref;
			p_formal_parameter_list_optional.parent = p_method_header_ref;
			p_token_1.parent = p_method_header_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_method_header_ref;
			Raise_method_header_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_header.production_kind.g_method_header_1, p_method_header_ref);
			return p_method_header_ref;
		}
		#endregion
	};
}
