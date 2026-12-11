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
	// class associated with syntax rule interface-declaration
	//

	[DataContract]
	public class	interface_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-declaration
		{
			g_interface_declaration_1 = 1,	// attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

		};
		#endregion
		#region production markers associated with the syntax rule interface-declaration

		// markers associated with production: interface-declaration -> attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_interface_modifiers_optional,
			m_partial_optional,
			m_identifier,
			m_variant_type_parameter_list_optional,
			m_interface_base_optional,
			m_type_parameter_constraints_clauses_optional,
			m_interface_body,
			m_semicolon_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-declaration

		//
		// Constructor associated with the following production(s)
		// interface-declaration -> attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

		//

		public interface_declaration (attributes_optional p_attributes_optional, interface_modifiers_optional p_interface_modifiers_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, interface_base_optional p_interface_base_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, interface_body p_interface_body, semicolon_sign_optional p_semicolon_sign_optional) : base ((uint) ProductionID._interface_declaration_ID, (uint) production_kind.g_interface_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_interface_modifiers_optional = p_interface_modifiers_optional;
			children[2] = m_partial_optional = p_partial_optional;
			children[3] = m_interface = p_token;
			children[4] = m_identifier = p_identifier;
			children[5] = m_variant_type_parameter_list_optional = p_variant_type_parameter_list_optional;
			children[6] = m_interface_base_optional = p_interface_base_optional;
			children[7] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children[8] = m_interface_body = p_interface_body;
			children[9] = m_semicolon_sign_optional = p_semicolon_sign_optional;
		}

		public interface_declaration () { }

		// Copy constructor

		public interface_declaration (interface_declaration p_interface_declaration) : base (p_interface_declaration.id, p_interface_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_declaration.appInfo;
			switch ((production_kind) p_interface_declaration.kind)
			{
				case production_kind.g_interface_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
					if ((children [0] = m_attributes_optional = (p_interface_declaration.m_attributes_optional != null) ? new attributes_optional (p_interface_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_interface_modifiers_optional = (p_interface_declaration.m_interface_modifiers_optional != null) ? new interface_modifiers_optional (p_interface_declaration.m_interface_modifiers_optional) : null) != null) m_interface_modifiers_optional.parent = this;
					if ((children [2] = m_partial_optional = (p_interface_declaration.m_partial_optional != null) ? new partial_optional (p_interface_declaration.m_partial_optional) : null) != null) m_partial_optional.parent = this;
					if ((children [3] = m_interface = (p_interface_declaration.m_interface != null) ? new SyntaxTreeToken (p_interface_declaration.m_interface) : null) != null) m_interface.parent = this;
					if ((children [4] = m_identifier = (p_interface_declaration.m_identifier != null) ? new identifier (p_interface_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [5] = m_variant_type_parameter_list_optional = (p_interface_declaration.m_variant_type_parameter_list_optional != null) ? new variant_type_parameter_list_optional (p_interface_declaration.m_variant_type_parameter_list_optional) : null) != null) m_variant_type_parameter_list_optional.parent = this;
					if ((children [6] = m_interface_base_optional = (p_interface_declaration.m_interface_base_optional != null) ? new interface_base_optional (p_interface_declaration.m_interface_base_optional) : null) != null) m_interface_base_optional.parent = this;
					if ((children [7] = m_type_parameter_constraints_clauses_optional = (p_interface_declaration.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_interface_declaration.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					if ((children [8] = m_interface_body = (p_interface_declaration.m_interface_body != null) ? new interface_body (p_interface_declaration.m_interface_body) : null) != null) m_interface_body.parent = this;
					if ((children [9] = m_semicolon_sign_optional = (p_interface_declaration.m_semicolon_sign_optional != null) ? new semicolon_sign_optional (p_interface_declaration.m_semicolon_sign_optional) : null) != null) m_semicolon_sign_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_interface_modifiers_optional?.Dispose ();
			m_partial_optional?.Dispose ();
			m_interface?.Dispose ();
			m_identifier?.Dispose ();
			m_variant_type_parameter_list_optional?.Dispose ();
			m_interface_base_optional?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();
			m_interface_body?.Dispose ();
			m_semicolon_sign_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-declaration

		//
		// Content changing function associated with following production(s)
		// interface-declaration -> attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

		//

		public void change(attributes_optional p_attributes_optional, interface_modifiers_optional p_interface_modifiers_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, interface_base_optional p_interface_base_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, interface_body p_interface_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_interface_modifiers_optional = p_interface_modifiers_optional;
			children [2] = m_partial_optional = p_partial_optional;
			children [3] = m_interface = p_token;
			children [4] = m_identifier = p_identifier;
			children [5] = m_variant_type_parameter_list_optional = p_variant_type_parameter_list_optional;
			children [6] = m_interface_base_optional = p_interface_base_optional;
			children [7] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children [8] = m_interface_body = p_interface_body;
			children [9] = m_semicolon_sign_optional = p_semicolon_sign_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_interface_modifiers_optional != null) && m_interface_modifiers_optional.checkInclusion (element) ||
				(m_partial_optional != null) && m_partial_optional.checkInclusion (element) ||
				(m_interface != null) && m_interface.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_variant_type_parameter_list_optional != null) && m_variant_type_parameter_list_optional.checkInclusion (element) ||
				(m_interface_base_optional != null) && m_interface_base_optional.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				(m_interface_body != null) && m_interface_body.checkInclusion (element) ||
				(m_semicolon_sign_optional != null) && m_semicolon_sign_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_declaration_1:
					// emit syntax tree node associated with production
					// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_interface_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_partial_optional.Emit (depth - 1);
					s += " ";
					s += m_interface.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_variant_type_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_interface_base_optional.Emit (depth - 1);
					s += " ";
					s += m_type_parameter_constraints_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_interface_body.Emit (depth - 1);
					s += " ";
					s += m_semicolon_sign_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_declaration_1:
					// emit syntax tree node associated with production
					// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interface_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_partial_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "interface";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_variant_type_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interface_base_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter_constraints_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interface_body.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_semicolon_sign_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_declaration.production_kind kind = (interface_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_declaration.production_kind.g_interface_declaration_1:
					// traverse syntax tree node associated with production
					// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

						m_attributes_optional.Visit (visitor, appData);
						m_interface_modifiers_optional.Visit (visitor, appData);
						m_partial_optional.Visit (visitor, appData);
						m_interface.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_variant_type_parameter_list_optional.Visit (visitor, appData);
						m_interface_base_optional.Visit (visitor, appData);
						m_type_parameter_constraints_clauses_optional.Visit (visitor, appData);
						m_interface_body.Visit (visitor, appData);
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
			m_interface_modifiers_optional?.reparent (this);
			m_partial_optional?.reparent (this);
			m_interface?.reparent (this);
			m_identifier?.reparent (this);
			m_variant_type_parameter_list_optional?.reparent (this);
			m_interface_base_optional?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
			m_interface_body?.reparent (this);
			m_semicolon_sign_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_interface_modifiers_optional = null;
			m_partial_optional = null;
			m_interface = null;
			m_identifier = null;
			m_variant_type_parameter_list_optional = null;
			m_interface_base_optional = null;
			m_type_parameter_constraints_clauses_optional = null;
			m_interface_body = null;
			m_semicolon_sign_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-declaration

		// counter of all nodes associated with syntax rule interface-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_interface_modifiers_optional")] public interface_modifiers_optional m_interface_modifiers_optional { get; private set; }
		[DataMember (Name = "m_partial_optional")] public partial_optional m_partial_optional { get; private set; }
		[DataMember (Name = "m_interface")] public SyntaxTreeToken m_interface { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_variant_type_parameter_list_optional")] public variant_type_parameter_list_optional m_variant_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_interface_base_optional")] public interface_base_optional m_interface_base_optional { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		[DataMember (Name = "m_interface_body")] public interface_body m_interface_body { get; private set; }
		[DataMember (Name = "m_semicolon_sign_optional")] public semicolon_sign_optional m_semicolon_sign_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-declaration

		// delegate function (callback) prototype associated with syntax rule interface-declaration
		public delegate bool interface_declaration_Callback (SyntaxTreeCallbackReason reason, interface_declaration.production_kind kind, interface_declaration p_interface_declaration);

		// event associated with syntax rule interface-declaration
		public event interface_declaration_Callback interface_declaration_Event;

		// event trigger associated with syntax rule interface-declaration
		public bool Raise_interface_declaration_Event (SyntaxTreeCallbackReason reason, interface_declaration.production_kind kind, interface_declaration p_interface_declaration)
		{
			bool? status = interface_declaration_Event?.Invoke (reason, kind, p_interface_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-declaration
		//

		public void Traverse (interface_declaration p_interface_declaration)
		{
			if (p_interface_declaration.isLocked())
				return;
			p_interface_declaration.dolock();
			interface_declaration.production_kind kind = (interface_declaration.production_kind) p_interface_declaration.kind;
			p_interface_declaration.turn_reset ();
			if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_declaration))
			switch (kind)
			{
				case interface_declaration.production_kind.g_interface_declaration_1:
					// traverse syntax tree node associated with production
					// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_attributes_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_interface_modifiers_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_partial_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_identifier);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_variant_type_parameter_list_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_interface_base_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_type_parameter_constraints_clauses_optional);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_interface_body);
					p_interface_declaration.turn_inc ();
					if (Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration))
						Traverse (p_interface_declaration.m_semicolon_sign_optional);
					p_interface_declaration.turn_inc ();
					Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_declaration);
				break;
			}
			Raise_interface_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_declaration);
			p_interface_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-declaration
		//

		public void TraverseCommon (interface_declaration p_interface_declaration)
		{
			interface_declaration.production_kind kind = (interface_declaration.production_kind) p_interface_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_declaration))
			switch (kind)
			{
				case interface_declaration.production_kind.g_interface_declaration_1:
					// traverse syntax tree node associated with production
					// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

						TraverseCommon (p_interface_declaration.m_attributes_optional);
						TraverseCommon (p_interface_declaration.m_interface_modifiers_optional);
						TraverseCommon (p_interface_declaration.m_partial_optional);
						TraverseCommon (p_interface_declaration.m_interface);
						TraverseCommon (p_interface_declaration.m_identifier);
						TraverseCommon (p_interface_declaration.m_variant_type_parameter_list_optional);
						TraverseCommon (p_interface_declaration.m_interface_base_optional);
						TraverseCommon (p_interface_declaration.m_type_parameter_constraints_clauses_optional);
						TraverseCommon (p_interface_declaration.m_interface_body);
						TraverseCommon (p_interface_declaration.m_semicolon_sign_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-declaration

		//
		// create syntax tree node associated with production
		// interface-declaration: attributes-optional interface-modifiers-optional partial-optional interface identifier variant-type-parameter-list-optional interface-base-optional type-parameter-constraints-clauses-optional interface-body semicolon-sign-optional

		//

		public interface_declaration interface_declaration_1 (attributes_optional p_attributes_optional, interface_modifiers_optional p_interface_modifiers_optional, partial_optional p_partial_optional, SyntaxTreeToken p_token, identifier p_identifier, variant_type_parameter_list_optional p_variant_type_parameter_list_optional, interface_base_optional p_interface_base_optional, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, interface_body p_interface_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			interface_declaration p_interface_declaration_ref = new interface_declaration(p_attributes_optional, p_interface_modifiers_optional, p_partial_optional, p_token, p_identifier, p_variant_type_parameter_list_optional, p_interface_base_optional, p_type_parameter_constraints_clauses_optional, p_interface_body, p_semicolon_sign_optional);
			p_attributes_optional.parent = p_interface_declaration_ref;
			p_interface_modifiers_optional.parent = p_interface_declaration_ref;
			p_partial_optional.parent = p_interface_declaration_ref;
			p_token.parent = p_interface_declaration_ref;
			p_identifier.parent = p_interface_declaration_ref;
			p_variant_type_parameter_list_optional.parent = p_interface_declaration_ref;
			p_interface_base_optional.parent = p_interface_declaration_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_interface_declaration_ref;
			p_interface_body.parent = p_interface_declaration_ref;
			p_semicolon_sign_optional.parent = p_interface_declaration_ref;
			Raise_interface_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_declaration.production_kind.g_interface_declaration_1, p_interface_declaration_ref);
			return p_interface_declaration_ref;
		}
		#endregion
	};
}
