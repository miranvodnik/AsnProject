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
	// class associated with syntax rule local-function-header
	//

	[DataContract]
	public class	local_function_header : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-function-header
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-function-header
		{
			g_local_function_header_1 = 1,	// local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		};
		#endregion
		#region production markers associated with the syntax rule local-function-header

		// markers associated with production: local-function-header -> local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		public enum production_marker_1 : ushort
		{
			m_local_function_modifiers_optional,
			m_ref_readonly_optional,
			m_return_type,
			m_identifier,
			m_type_parameter_list_optional,
			m_formal_parameter_list_optional,
			m_type_parameter_constraints_clauses_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-function-header

		// Constructor declaration(s) associated with production(s) of syntax rule local-function-header

		//
		// Constructor associated with the following production(s)
		// local-function-header -> local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public local_function_header (local_function_modifiers_optional p_local_function_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional) : base ((uint) ProductionID._local_function_header_ID, (uint) production_kind.g_local_function_header_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children[0] = m_local_function_modifiers_optional = p_local_function_modifiers_optional;
			children[1] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[2] = m_return_type = p_return_type;
			children[3] = m_identifier = p_identifier;
			children[4] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children[5] = m_lrb = p_token;
			children[6] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children[7] = m_rrb = p_token_1;
			children[8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
		}

		public local_function_header () { }

		// Copy constructor

		public local_function_header (local_function_header p_local_function_header) : base (p_local_function_header.id, p_local_function_header.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_function_header.appInfo;
			switch ((production_kind) p_local_function_header.kind)
			{
				case production_kind.g_local_function_header_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
					if ((children [0] = m_local_function_modifiers_optional = (p_local_function_header.m_local_function_modifiers_optional != null) ? new local_function_modifiers_optional (p_local_function_header.m_local_function_modifiers_optional) : null) != null) m_local_function_modifiers_optional.parent = this;
					if ((children [1] = m_ref_readonly_optional = (p_local_function_header.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_local_function_header.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [2] = m_return_type = (p_local_function_header.m_return_type != null) ? new return_type (p_local_function_header.m_return_type) : null) != null) m_return_type.parent = this;
					if ((children [3] = m_identifier = (p_local_function_header.m_identifier != null) ? new identifier (p_local_function_header.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [4] = m_type_parameter_list_optional = (p_local_function_header.m_type_parameter_list_optional != null) ? new type_parameter_list_optional (p_local_function_header.m_type_parameter_list_optional) : null) != null) m_type_parameter_list_optional.parent = this;
					if ((children [5] = m_lrb = (p_local_function_header.m_lrb != null) ? new SyntaxTreeToken (p_local_function_header.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [6] = m_formal_parameter_list_optional = (p_local_function_header.m_formal_parameter_list_optional != null) ? new formal_parameter_list_optional (p_local_function_header.m_formal_parameter_list_optional) : null) != null) m_formal_parameter_list_optional.parent = this;
					if ((children [7] = m_rrb = (p_local_function_header.m_rrb != null) ? new SyntaxTreeToken (p_local_function_header.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [8] = m_type_parameter_constraints_clauses_optional = (p_local_function_header.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_local_function_header.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_function_header" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_function_header (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_function_modifiers_optional?.Dispose ();
			m_ref_readonly_optional?.Dispose ();
			m_return_type?.Dispose ();
			m_identifier?.Dispose ();
			m_type_parameter_list_optional?.Dispose ();
			m_lrb?.Dispose ();
			m_formal_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-function-header

		// Content changing function(s) associated with production(s) of syntax rule local-function-header

		//
		// Content changing function associated with following production(s)
		// local-function-header -> local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public void change(local_function_modifiers_optional p_local_function_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_local_function_header_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 9);
			children [0] = m_local_function_modifiers_optional = p_local_function_modifiers_optional;
			children [1] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [2] = m_return_type = p_return_type;
			children [3] = m_identifier = p_identifier;
			children [4] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children [5] = m_lrb = p_token;
			children [6] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children [7] = m_rrb = p_token_1;
			children [8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-function-header
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_function_modifiers_optional != null) && m_local_function_modifiers_optional.checkInclusion (element) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_return_type != null) && m_return_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_type_parameter_list_optional != null) && m_type_parameter_list_optional.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_formal_parameter_list_optional != null) && m_formal_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-function-header

		//
		// emit production tree node associated with any production of syntax rule local-function-header
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_function_header_1:
					// emit syntax tree node associated with production
					// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					s += m_local_function_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_return_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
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
		// emit production tree node associated with any production of syntax rule local-function-header
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_function_header (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_function_header_1:
					// emit syntax tree node associated with production
					// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					s += m_local_function_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_return_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-function-header

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-header with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_function_header.production_kind kind = (local_function_header.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_function_header.production_kind.g_local_function_header_1:
					// traverse syntax tree node associated with production
					// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

						m_local_function_modifiers_optional.Visit (visitor, appData);
						m_ref_readonly_optional.Visit (visitor, appData);
						m_return_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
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

			m_local_function_modifiers_optional?.reparent (this);
			m_ref_readonly_optional?.reparent (this);
			m_return_type?.reparent (this);
			m_identifier?.reparent (this);
			m_type_parameter_list_optional?.reparent (this);
			m_lrb?.reparent (this);
			m_formal_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-function-header
		//

		public void _init ()
		{
			m_local_function_modifiers_optional = null;
			m_ref_readonly_optional = null;
			m_return_type = null;
			m_identifier = null;
			m_type_parameter_list_optional = null;
			m_lrb = null;
			m_formal_parameter_list_optional = null;
			m_rrb = null;
			m_type_parameter_constraints_clauses_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-function-header

		// counter of all nodes associated with syntax rule local-function-header
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-function-header
		[DataMember (Name = "m_local_function_modifiers_optional")] public local_function_modifiers_optional m_local_function_modifiers_optional { get; private set; }
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_return_type")] public return_type m_return_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_type_parameter_list_optional")] public type_parameter_list_optional m_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_formal_parameter_list_optional")] public formal_parameter_list_optional m_formal_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-function-header

		// delegate function (callback) prototype associated with syntax rule local-function-header
		public delegate bool local_function_header_Callback (SyntaxTreeCallbackReason reason, local_function_header.production_kind kind, local_function_header p_local_function_header);

		// event associated with syntax rule local-function-header
		public event local_function_header_Callback local_function_header_Event;

		// event trigger associated with syntax rule local-function-header
		public bool Raise_local_function_header_Event (SyntaxTreeCallbackReason reason, local_function_header.production_kind kind, local_function_header p_local_function_header)
		{
			bool? status = local_function_header_Event?.Invoke (reason, kind, p_local_function_header);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-function-header
		//
		// traverse syntax tree node associated with any production of syntax rule local-function-header
		//

		public void Traverse (local_function_header p_local_function_header)
		{
			if (p_local_function_header.isLocked())
				return;
			p_local_function_header.dolock();
			local_function_header.production_kind kind = (local_function_header.production_kind) p_local_function_header.kind;
			p_local_function_header.turn_reset ();
			if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_function_header))
			switch (kind)
			{
				case local_function_header.production_kind.g_local_function_header_1:
					// traverse syntax tree node associated with production
					// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_local_function_modifiers_optional);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_ref_readonly_optional);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_return_type);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_identifier);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_type_parameter_list_optional);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_formal_parameter_list_optional);
					p_local_function_header.turn_inc ();
					if (Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header))
						Traverse (p_local_function_header.m_type_parameter_constraints_clauses_optional);
					p_local_function_header.turn_inc ();
					Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_local_function_header);
				break;
			}
			Raise_local_function_header_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_function_header);
			p_local_function_header.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-header
		//

		public void TraverseCommon (local_function_header p_local_function_header)
		{
			local_function_header.production_kind kind = (local_function_header.production_kind) p_local_function_header.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_function_header))
			switch (kind)
			{
				case local_function_header.production_kind.g_local_function_header_1:
					// traverse syntax tree node associated with production
					// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

						TraverseCommon (p_local_function_header.m_local_function_modifiers_optional);
						TraverseCommon (p_local_function_header.m_ref_readonly_optional);
						TraverseCommon (p_local_function_header.m_return_type);
						TraverseCommon (p_local_function_header.m_identifier);
						TraverseCommon (p_local_function_header.m_type_parameter_list_optional);
						TraverseCommon (p_local_function_header.m_lrb);
						TraverseCommon (p_local_function_header.m_formal_parameter_list_optional);
						TraverseCommon (p_local_function_header.m_rrb);
						TraverseCommon (p_local_function_header.m_type_parameter_constraints_clauses_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_function_header);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-function-header

		//
		// create syntax tree node associated with production
		// local-function-header: local-function-modifiers-optional ref-readonly-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional

		//

		public local_function_header local_function_header_1 (local_function_modifiers_optional p_local_function_modifiers_optional, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional)
		{
			local_function_header p_local_function_header_ref = new local_function_header(p_local_function_modifiers_optional, p_ref_readonly_optional, p_return_type, p_identifier, p_type_parameter_list_optional, p_token, p_formal_parameter_list_optional, p_token_1, p_type_parameter_constraints_clauses_optional);
			p_local_function_modifiers_optional.parent = p_local_function_header_ref;
			p_ref_readonly_optional.parent = p_local_function_header_ref;
			p_return_type.parent = p_local_function_header_ref;
			p_identifier.parent = p_local_function_header_ref;
			p_type_parameter_list_optional.parent = p_local_function_header_ref;
			p_token.parent = p_local_function_header_ref;
			p_formal_parameter_list_optional.parent = p_local_function_header_ref;
			p_token_1.parent = p_local_function_header_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_local_function_header_ref;
			Raise_local_function_header_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_header.production_kind.g_local_function_header_1, p_local_function_header_ref);
			return p_local_function_header_ref;
		}
		#endregion
	};
}
