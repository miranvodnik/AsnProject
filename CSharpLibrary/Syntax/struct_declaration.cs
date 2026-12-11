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
	// class associated with syntax rule struct-declaration
	//

	[DataContract]
	public class	struct_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-declaration
		{
			g_struct_declaration_1 = 1,	// attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

		};
		#endregion
		#region production markers associated with the syntax rule struct-declaration

		// markers associated with production: struct-declaration -> attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_struct_modifiers_optional,
			m_ref_optional,
			m_partial_optional,
			m_identifier,
			m_type_parameter_list_optional,
			m_struct_interfaces_optional,
			m_type_parameter_constraints_clauses_optional,
			m_struct_body,
			m_semicolon_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule struct-declaration

		//
		// Constructor associated with the following production(s)
		// struct-declaration -> attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

		//

		public struct_declaration (attributes_optional p_attributes_optional, struct_modifiers_optional p_struct_modifiers_optional, ref_optional p_ref_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, struct_interfaces_optional p_struct_interfaces_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, struct_body p_struct_body, semicolon_sign_optional p_semicolon_sign_optional) : base ((uint) ProductionID._struct_declaration_ID, (uint) production_kind.g_struct_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_struct_modifiers_optional = p_struct_modifiers_optional;
			children[2] = m_ref_optional = p_ref_optional;
			children[3] = m_partial_optional = p_partial_optional;
			children[4] = m_struct = p_token;
			children[5] = m_identifier = p_identifier;
			children[6] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children[7] = m_struct_interfaces_optional = p_struct_interfaces_optional;
			children[8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children[9] = m_struct_body = p_struct_body;
			children[10] = m_semicolon_sign_optional = p_semicolon_sign_optional;
		}

		public struct_declaration () { }

		// Copy constructor

		public struct_declaration (struct_declaration p_struct_declaration) : base (p_struct_declaration.id, p_struct_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_declaration.appInfo;
			switch ((production_kind) p_struct_declaration.kind)
			{
				case production_kind.g_struct_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
					if ((children [0] = m_attributes_optional = (p_struct_declaration.m_attributes_optional != null) ? new attributes_optional (p_struct_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_struct_modifiers_optional = (p_struct_declaration.m_struct_modifiers_optional != null) ? new struct_modifiers_optional (p_struct_declaration.m_struct_modifiers_optional) : null) != null) m_struct_modifiers_optional.parent = this;
					if ((children [2] = m_ref_optional = (p_struct_declaration.m_ref_optional != null) ? new ref_optional (p_struct_declaration.m_ref_optional) : null) != null) m_ref_optional.parent = this;
					if ((children [3] = m_partial_optional = (p_struct_declaration.m_partial_optional != null) ? new partial_optional (p_struct_declaration.m_partial_optional) : null) != null) m_partial_optional.parent = this;
					if ((children [4] = m_struct = (p_struct_declaration.m_struct != null) ? new SyntaxTreeToken (p_struct_declaration.m_struct) : null) != null) m_struct.parent = this;
					if ((children [5] = m_identifier = (p_struct_declaration.m_identifier != null) ? new identifier (p_struct_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [6] = m_type_parameter_list_optional = (p_struct_declaration.m_type_parameter_list_optional != null) ? new type_parameter_list_optional (p_struct_declaration.m_type_parameter_list_optional) : null) != null) m_type_parameter_list_optional.parent = this;
					if ((children [7] = m_struct_interfaces_optional = (p_struct_declaration.m_struct_interfaces_optional != null) ? new struct_interfaces_optional (p_struct_declaration.m_struct_interfaces_optional) : null) != null) m_struct_interfaces_optional.parent = this;
					if ((children [8] = m_type_parameter_constraints_clauses_optional = (p_struct_declaration.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_struct_declaration.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					if ((children [9] = m_struct_body = (p_struct_declaration.m_struct_body != null) ? new struct_body (p_struct_declaration.m_struct_body) : null) != null) m_struct_body.parent = this;
					if ((children [10] = m_semicolon_sign_optional = (p_struct_declaration.m_semicolon_sign_optional != null) ? new semicolon_sign_optional (p_struct_declaration.m_semicolon_sign_optional) : null) != null) m_semicolon_sign_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_struct_modifiers_optional?.Dispose ();
			m_ref_optional?.Dispose ();
			m_partial_optional?.Dispose ();
			m_struct?.Dispose ();
			m_identifier?.Dispose ();
			m_type_parameter_list_optional?.Dispose ();
			m_struct_interfaces_optional?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();
			m_struct_body?.Dispose ();
			m_semicolon_sign_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-declaration

		// Content changing function(s) associated with production(s) of syntax rule struct-declaration

		//
		// Content changing function associated with following production(s)
		// struct-declaration -> attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

		//

		public void change(attributes_optional p_attributes_optional, struct_modifiers_optional p_struct_modifiers_optional, ref_optional p_ref_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, struct_interfaces_optional p_struct_interfaces_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, struct_body p_struct_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 11);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_struct_modifiers_optional = p_struct_modifiers_optional;
			children [2] = m_ref_optional = p_ref_optional;
			children [3] = m_partial_optional = p_partial_optional;
			children [4] = m_struct = p_token;
			children [5] = m_identifier = p_identifier;
			children [6] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children [7] = m_struct_interfaces_optional = p_struct_interfaces_optional;
			children [8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children [9] = m_struct_body = p_struct_body;
			children [10] = m_semicolon_sign_optional = p_semicolon_sign_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_struct_modifiers_optional != null) && m_struct_modifiers_optional.checkInclusion (element) ||
				(m_ref_optional != null) && m_ref_optional.checkInclusion (element) ||
				(m_partial_optional != null) && m_partial_optional.checkInclusion (element) ||
				(m_struct != null) && m_struct.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_type_parameter_list_optional != null) && m_type_parameter_list_optional.checkInclusion (element) ||
				(m_struct_interfaces_optional != null) && m_struct_interfaces_optional.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				(m_struct_body != null) && m_struct_body.checkInclusion (element) ||
				(m_semicolon_sign_optional != null) && m_semicolon_sign_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-declaration

		//
		// emit production tree node associated with any production of syntax rule struct-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_declaration_1:
					// emit syntax tree node associated with production
					// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_struct_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_ref_optional.Emit (depth - 1);
					s += " ";
					s += m_partial_optional.Emit (depth - 1);
					s += " ";
					s += m_struct.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_struct_interfaces_optional.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_constraints_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_struct_body.Emit (depth - 1);
					s += " ";
					s += m_semicolon_sign_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_declaration_1:
					// emit syntax tree node associated with production
					// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_struct_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_ref_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_partial_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "struct";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_struct_interfaces_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter_constraints_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_struct_body.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_semicolon_sign_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_declaration.production_kind kind = (struct_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_declaration.production_kind.g_struct_declaration_1:
					// traverse syntax tree node associated with production
					// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

						m_attributes_optional.Visit (visitor, appData);
						m_struct_modifiers_optional.Visit (visitor, appData);
						m_ref_optional.Visit (visitor, appData);
						m_partial_optional.Visit (visitor, appData);
						m_struct.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_type_parameter_list_optional.Visit (visitor, appData);
						m_struct_interfaces_optional.Visit (visitor, appData);
						m_type_parameter_constraints_clauses_optional.Visit (visitor, appData);
						m_struct_body.Visit (visitor, appData);
						m_semicolon_sign_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_struct_modifiers_optional?.reparent (this);
			m_ref_optional?.reparent (this);
			m_partial_optional?.reparent (this);
			m_struct?.reparent (this);
			m_identifier?.reparent (this);
			m_type_parameter_list_optional?.reparent (this);
			m_struct_interfaces_optional?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
			m_struct_body?.reparent (this);
			m_semicolon_sign_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_struct_modifiers_optional = null;
			m_ref_optional = null;
			m_partial_optional = null;
			m_struct = null;
			m_identifier = null;
			m_type_parameter_list_optional = null;
			m_struct_interfaces_optional = null;
			m_type_parameter_constraints_clauses_optional = null;
			m_struct_body = null;
			m_semicolon_sign_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-declaration

		// counter of all nodes associated with syntax rule struct-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_struct_modifiers_optional")] public struct_modifiers_optional m_struct_modifiers_optional { get; private set; }
		[DataMember (Name = "m_ref_optional")] public ref_optional m_ref_optional { get; private set; }
		[DataMember (Name = "m_partial_optional")] public partial_optional m_partial_optional { get; private set; }
		[DataMember (Name = "m_struct")] public SyntaxTreeToken m_struct { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_type_parameter_list_optional")] public type_parameter_list_optional m_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_struct_interfaces_optional")] public struct_interfaces_optional m_struct_interfaces_optional { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		[DataMember (Name = "m_struct_body")] public struct_body m_struct_body { get; private set; }
		[DataMember (Name = "m_semicolon_sign_optional")] public semicolon_sign_optional m_semicolon_sign_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-declaration

		// delegate function (callback) prototype associated with syntax rule struct-declaration
		public delegate bool struct_declaration_Callback (SyntaxTreeCallbackReason reason, struct_declaration.production_kind kind, struct_declaration p_struct_declaration);

		// event associated with syntax rule struct-declaration
		public event struct_declaration_Callback struct_declaration_Event;

		// event trigger associated with syntax rule struct-declaration
		public bool Raise_struct_declaration_Event (SyntaxTreeCallbackReason reason, struct_declaration.production_kind kind, struct_declaration p_struct_declaration)
		{
			bool? status = struct_declaration_Event?.Invoke (reason, kind, p_struct_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule struct-declaration
		//

		public void Traverse (struct_declaration p_struct_declaration)
		{
			if (p_struct_declaration.isLocked())
				return;
			p_struct_declaration.dolock();
			struct_declaration.production_kind kind = (struct_declaration.production_kind) p_struct_declaration.kind;
			p_struct_declaration.turn_reset ();
			if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_declaration))
			switch (kind)
			{
				case struct_declaration.production_kind.g_struct_declaration_1:
					// traverse syntax tree node associated with production
					// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_attributes_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_struct_modifiers_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_ref_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_partial_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_identifier);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_type_parameter_list_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_struct_interfaces_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_type_parameter_constraints_clauses_optional);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_struct_body);
					p_struct_declaration.turn_inc ();
					if (Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration))
						Traverse (p_struct_declaration.m_semicolon_sign_optional);
					p_struct_declaration.turn_inc ();
					Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_declaration);
				break;
			}
			Raise_struct_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_declaration);
			p_struct_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-declaration
		//

		public void TraverseCommon (struct_declaration p_struct_declaration)
		{
			struct_declaration.production_kind kind = (struct_declaration.production_kind) p_struct_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_declaration))
			switch (kind)
			{
				case struct_declaration.production_kind.g_struct_declaration_1:
					// traverse syntax tree node associated with production
					// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

						TraverseCommon (p_struct_declaration.m_attributes_optional);
						TraverseCommon (p_struct_declaration.m_struct_modifiers_optional);
						TraverseCommon (p_struct_declaration.m_ref_optional);
						TraverseCommon (p_struct_declaration.m_partial_optional);
						TraverseCommon (p_struct_declaration.m_struct);
						TraverseCommon (p_struct_declaration.m_identifier);
						TraverseCommon (p_struct_declaration.m_type_parameter_list_optional);
						TraverseCommon (p_struct_declaration.m_struct_interfaces_optional);
						TraverseCommon (p_struct_declaration.m_type_parameter_constraints_clauses_optional);
						TraverseCommon (p_struct_declaration.m_struct_body);
						TraverseCommon (p_struct_declaration.m_semicolon_sign_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-declaration

		//
		// create syntax tree node associated with production
		// struct-declaration: attributes-optional struct-modifiers-optional ref-optional partial-optional struct identifier type-parameter-list-optional struct-interfaces-optional type-parameter-constraints-clauses-optional struct-body semicolon-sign-optional

		//

		public struct_declaration struct_declaration_1 (attributes_optional p_attributes_optional, struct_modifiers_optional p_struct_modifiers_optional, ref_optional p_ref_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, struct_interfaces_optional p_struct_interfaces_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, struct_body p_struct_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			struct_declaration p_struct_declaration_ref = new struct_declaration(p_attributes_optional, p_struct_modifiers_optional, p_ref_optional, p_partial_optional, p_token, p_identifier, p_type_parameter_list_optional, p_struct_interfaces_optional, p_type_parameter_constraints_clauses_optional, p_struct_body, p_semicolon_sign_optional);
			p_attributes_optional.parent = p_struct_declaration_ref;
			p_struct_modifiers_optional.parent = p_struct_declaration_ref;
			p_ref_optional.parent = p_struct_declaration_ref;
			p_partial_optional.parent = p_struct_declaration_ref;
			p_token.parent = p_struct_declaration_ref;
			p_identifier.parent = p_struct_declaration_ref;
			p_type_parameter_list_optional.parent = p_struct_declaration_ref;
			p_struct_interfaces_optional.parent = p_struct_declaration_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_struct_declaration_ref;
			p_struct_body.parent = p_struct_declaration_ref;
			p_semicolon_sign_optional.parent = p_struct_declaration_ref;
			Raise_struct_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_declaration.production_kind.g_struct_declaration_1, p_struct_declaration_ref);
			return p_struct_declaration_ref;
		}
		#endregion
	};
}
