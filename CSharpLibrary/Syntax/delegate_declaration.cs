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
	// class associated with syntax rule delegate-declaration
	//

	[DataContract]
	public class	delegate_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule delegate-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule delegate-declaration
		{
			g_delegate_declaration_1 = 1,	// attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		};
		#endregion
		#region production markers associated with the syntax rule delegate-declaration

		// markers associated with production: delegate-declaration -> attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_delegate_modifiers_optional,
			m_ref_readonly_optional,
			m_return_type,
			m_identifier,
			m_variant_type_parameter_list_optional,
			m_formal_parameter_list_optional,
			m_type_parameter_constraints_clauses_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule delegate-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule delegate-declaration

		//
		// Constructor associated with the following production(s)
		// delegate-declaration -> attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public delegate_declaration (attributes_optional p_attributes_optional, delegate_modifiers_optional p_delegate_modifiers_optional, SyntaxTreeToken p_token, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, SyntaxTreeToken p_token_1, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_2, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_3) : base ((uint) ProductionID._delegate_declaration_ID, (uint) production_kind.g_delegate_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 12);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_delegate_modifiers_optional = p_delegate_modifiers_optional;
			children[2] = m_delegate = p_token;
			children[3] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[4] = m_return_type = p_return_type;
			children[5] = m_identifier = p_identifier;
			children[6] = m_variant_type_parameter_list_optional = p_variant_type_parameter_list_optional;
			children[7] = m_lrb = p_token_1;
			children[8] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children[9] = m_rrb = p_token_2;
			children[10] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children[11] = m_semicolon = p_token_3;
		}

		public delegate_declaration () { }

		// Copy constructor

		public delegate_declaration (delegate_declaration p_delegate_declaration) : base (p_delegate_declaration.id, p_delegate_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_delegate_declaration.appInfo;
			switch ((production_kind) p_delegate_declaration.kind)
			{
				case production_kind.g_delegate_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 12);
					if ((children [0] = m_attributes_optional = (p_delegate_declaration.m_attributes_optional != null) ? new attributes_optional (p_delegate_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_delegate_modifiers_optional = (p_delegate_declaration.m_delegate_modifiers_optional != null) ? new delegate_modifiers_optional (p_delegate_declaration.m_delegate_modifiers_optional) : null) != null) m_delegate_modifiers_optional.parent = this;
					if ((children [2] = m_delegate = (p_delegate_declaration.m_delegate != null) ? new SyntaxTreeToken (p_delegate_declaration.m_delegate) : null) != null) m_delegate.parent = this;
					if ((children [3] = m_ref_readonly_optional = (p_delegate_declaration.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_delegate_declaration.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [4] = m_return_type = (p_delegate_declaration.m_return_type != null) ? new return_type (p_delegate_declaration.m_return_type) : null) != null) m_return_type.parent = this;
					if ((children [5] = m_identifier = (p_delegate_declaration.m_identifier != null) ? new identifier (p_delegate_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [6] = m_variant_type_parameter_list_optional = (p_delegate_declaration.m_variant_type_parameter_list_optional != null) ? new variant_type_parameter_list_optional (p_delegate_declaration.m_variant_type_parameter_list_optional) : null) != null) m_variant_type_parameter_list_optional.parent = this;
					if ((children [7] = m_lrb = (p_delegate_declaration.m_lrb != null) ? new SyntaxTreeToken (p_delegate_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [8] = m_formal_parameter_list_optional = (p_delegate_declaration.m_formal_parameter_list_optional != null) ? new formal_parameter_list_optional (p_delegate_declaration.m_formal_parameter_list_optional) : null) != null) m_formal_parameter_list_optional.parent = this;
					if ((children [9] = m_rrb = (p_delegate_declaration.m_rrb != null) ? new SyntaxTreeToken (p_delegate_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [10] = m_type_parameter_constraints_clauses_optional = (p_delegate_declaration.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_delegate_declaration.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					if ((children [11] = m_semicolon = (p_delegate_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_delegate_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "delegate_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new delegate_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_delegate_modifiers_optional?.Dispose ();
			m_delegate?.Dispose ();
			m_ref_readonly_optional?.Dispose ();
			m_return_type?.Dispose ();
			m_identifier?.Dispose ();
			m_variant_type_parameter_list_optional?.Dispose ();
			m_lrb?.Dispose ();
			m_formal_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule delegate-declaration

		// Content changing function(s) associated with production(s) of syntax rule delegate-declaration

		//
		// Content changing function associated with following production(s)
		// delegate-declaration -> attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public void change(attributes_optional p_attributes_optional, delegate_modifiers_optional p_delegate_modifiers_optional, SyntaxTreeToken p_token, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, SyntaxTreeToken p_token_1, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_2, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_3)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 12);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_delegate_modifiers_optional = p_delegate_modifiers_optional;
			children [2] = m_delegate = p_token;
			children [3] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [4] = m_return_type = p_return_type;
			children [5] = m_identifier = p_identifier;
			children [6] = m_variant_type_parameter_list_optional = p_variant_type_parameter_list_optional;
			children [7] = m_lrb = p_token_1;
			children [8] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children [9] = m_rrb = p_token_2;
			children [10] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children [11] = m_semicolon = p_token_3;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule delegate-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_delegate_modifiers_optional != null) && m_delegate_modifiers_optional.checkInclusion (element) ||
				(m_delegate != null) && m_delegate.checkInclusion (element) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_return_type != null) && m_return_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_variant_type_parameter_list_optional != null) && m_variant_type_parameter_list_optional.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_formal_parameter_list_optional != null) && m_formal_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule delegate-declaration

		//
		// emit production tree node associated with any production of syntax rule delegate-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_delegate_declaration_1:
					// emit syntax tree node associated with production
					// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_delegate_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_delegate.Emit (depth - 1);
					s += " ";
					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_return_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_variant_type_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_constraints_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule delegate-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "delegate_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_delegate_declaration_1:
					// emit syntax tree node associated with production
					// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_delegate_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "delegate";
					s += ' ';
					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_return_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_variant_type_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_formal_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_type_parameter_constraints_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule delegate-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			delegate_declaration.production_kind kind = (delegate_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case delegate_declaration.production_kind.g_delegate_declaration_1:
					// traverse syntax tree node associated with production
					// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

						m_attributes_optional.Visit (visitor, appData);
						m_delegate_modifiers_optional.Visit (visitor, appData);
						m_delegate.Visit (visitor, appData);
						m_ref_readonly_optional.Visit (visitor, appData);
						m_return_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_variant_type_parameter_list_optional.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_formal_parameter_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_type_parameter_constraints_clauses_optional.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_delegate_modifiers_optional?.reparent (this);
			m_delegate?.reparent (this);
			m_ref_readonly_optional?.reparent (this);
			m_return_type?.reparent (this);
			m_identifier?.reparent (this);
			m_variant_type_parameter_list_optional?.reparent (this);
			m_lrb?.reparent (this);
			m_formal_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule delegate-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_delegate_modifiers_optional = null;
			m_delegate = null;
			m_ref_readonly_optional = null;
			m_return_type = null;
			m_identifier = null;
			m_variant_type_parameter_list_optional = null;
			m_lrb = null;
			m_formal_parameter_list_optional = null;
			m_rrb = null;
			m_type_parameter_constraints_clauses_optional = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule delegate-declaration

		// counter of all nodes associated with syntax rule delegate-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule delegate-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_delegate_modifiers_optional")] public delegate_modifiers_optional m_delegate_modifiers_optional { get; private set; }
		[DataMember (Name = "m_delegate")] public SyntaxTreeToken m_delegate { get; private set; }
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_return_type")] public return_type m_return_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_variant_type_parameter_list_optional")] public variant_type_parameter_list_optional m_variant_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_formal_parameter_list_optional")] public formal_parameter_list_optional m_formal_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule delegate-declaration

		// delegate function (callback) prototype associated with syntax rule delegate-declaration
		public delegate bool delegate_declaration_Callback (SyntaxTreeCallbackReason reason, delegate_declaration.production_kind kind, delegate_declaration p_delegate_declaration);

		// event associated with syntax rule delegate-declaration
		public event delegate_declaration_Callback delegate_declaration_Event;

		// event trigger associated with syntax rule delegate-declaration
		public bool Raise_delegate_declaration_Event (SyntaxTreeCallbackReason reason, delegate_declaration.production_kind kind, delegate_declaration p_delegate_declaration)
		{
			bool? status = delegate_declaration_Event?.Invoke (reason, kind, p_delegate_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule delegate-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule delegate-declaration
		//

		public void Traverse (delegate_declaration p_delegate_declaration)
		{
			if (p_delegate_declaration.isLocked())
				return;
			p_delegate_declaration.dolock();
			delegate_declaration.production_kind kind = (delegate_declaration.production_kind) p_delegate_declaration.kind;
			p_delegate_declaration.turn_reset ();
			if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_delegate_declaration))
			switch (kind)
			{
				case delegate_declaration.production_kind.g_delegate_declaration_1:
					// traverse syntax tree node associated with production
					// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_attributes_optional);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_delegate_modifiers_optional);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_ref_readonly_optional);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_return_type);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_identifier);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_variant_type_parameter_list_optional);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_formal_parameter_list_optional);
					p_delegate_declaration.turn_inc ();
					if (Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration))
						Traverse (p_delegate_declaration.m_type_parameter_constraints_clauses_optional);
					p_delegate_declaration.turn_inc ();
					Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_declaration);
				break;
			}
			Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_delegate_declaration);
			p_delegate_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-declaration
		//

		public void TraverseCommon (delegate_declaration p_delegate_declaration)
		{
			delegate_declaration.production_kind kind = (delegate_declaration.production_kind) p_delegate_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_delegate_declaration))
			switch (kind)
			{
				case delegate_declaration.production_kind.g_delegate_declaration_1:
					// traverse syntax tree node associated with production
					// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

						TraverseCommon (p_delegate_declaration.m_attributes_optional);
						TraverseCommon (p_delegate_declaration.m_delegate_modifiers_optional);
						TraverseCommon (p_delegate_declaration.m_delegate);
						TraverseCommon (p_delegate_declaration.m_ref_readonly_optional);
						TraverseCommon (p_delegate_declaration.m_return_type);
						TraverseCommon (p_delegate_declaration.m_identifier);
						TraverseCommon (p_delegate_declaration.m_variant_type_parameter_list_optional);
						TraverseCommon (p_delegate_declaration.m_lrb);
						TraverseCommon (p_delegate_declaration.m_formal_parameter_list_optional);
						TraverseCommon (p_delegate_declaration.m_rrb);
						TraverseCommon (p_delegate_declaration.m_type_parameter_constraints_clauses_optional);
						TraverseCommon (p_delegate_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_delegate_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule delegate-declaration

		//
		// create syntax tree node associated with production
		// delegate-declaration: attributes-optional delegate-modifiers-optional delegate ref-readonly-optional return-type identifier variant-type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public delegate_declaration delegate_declaration_1 (attributes_optional p_attributes_optional, delegate_modifiers_optional p_delegate_modifiers_optional, SyntaxTreeToken p_token, ref_readonly_optional p_ref_readonly_optional, return_type p_return_type, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, SyntaxTreeToken p_token_1, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_2, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_3)
		{
			delegate_declaration p_delegate_declaration_ref = new delegate_declaration(p_attributes_optional, p_delegate_modifiers_optional, p_token, p_ref_readonly_optional, p_return_type, p_identifier, p_variant_type_parameter_list_optional, p_token_1, p_formal_parameter_list_optional, p_token_2, p_type_parameter_constraints_clauses_optional, p_token_3);
			p_attributes_optional.parent = p_delegate_declaration_ref;
			p_delegate_modifiers_optional.parent = p_delegate_declaration_ref;
			p_token.parent = p_delegate_declaration_ref;
			p_ref_readonly_optional.parent = p_delegate_declaration_ref;
			p_return_type.parent = p_delegate_declaration_ref;
			p_identifier.parent = p_delegate_declaration_ref;
			p_variant_type_parameter_list_optional.parent = p_delegate_declaration_ref;
			p_token_1.parent = p_delegate_declaration_ref;
			p_formal_parameter_list_optional.parent = p_delegate_declaration_ref;
			p_token_2.parent = p_delegate_declaration_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_delegate_declaration_ref;
			p_token_3.parent = p_delegate_declaration_ref;
			Raise_delegate_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_declaration.production_kind.g_delegate_declaration_1, p_delegate_declaration_ref);
			return p_delegate_declaration_ref;
		}
		#endregion
	};
}
