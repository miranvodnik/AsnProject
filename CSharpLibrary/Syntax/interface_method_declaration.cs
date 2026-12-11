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
	// class associated with syntax rule interface-method-declaration
	//

	[DataContract]
	public class	interface_method_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interface-method-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interface-method-declaration
		{
			g_interface_method_declaration_1 = 1,	// attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		};
		#endregion
		#region production markers associated with the syntax rule interface-method-declaration

		// markers associated with production: interface-method-declaration -> attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_new_optional,
			m_return_type,
			m_identifier,
			m_type_parameter_list_optional,
			m_formal_parameter_list_optional,
			m_type_parameter_constraints_clauses_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interface-method-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule interface-method-declaration

		//
		// Constructor associated with the following production(s)
		// interface-method-declaration -> attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public interface_method_declaration (attributes_optional p_attributes_optional, new_optional p_new_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._interface_method_declaration_ID, (uint) production_kind.g_interface_method_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_new_optional = p_new_optional;
			children[2] = m_return_type = p_return_type;
			children[3] = m_identifier = p_identifier;
			children[4] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children[5] = m_lrb = p_token;
			children[6] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children[7] = m_rrb = p_token_1;
			children[8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children[9] = m_semicolon = p_token_2;
		}

		public interface_method_declaration () { }

		// Copy constructor

		public interface_method_declaration (interface_method_declaration p_interface_method_declaration) : base (p_interface_method_declaration.id, p_interface_method_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interface_method_declaration.appInfo;
			switch ((production_kind) p_interface_method_declaration.kind)
			{
				case production_kind.g_interface_method_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
					if ((children [0] = m_attributes_optional = (p_interface_method_declaration.m_attributes_optional != null) ? new attributes_optional (p_interface_method_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_new_optional = (p_interface_method_declaration.m_new_optional != null) ? new new_optional (p_interface_method_declaration.m_new_optional) : null) != null) m_new_optional.parent = this;
					if ((children [2] = m_return_type = (p_interface_method_declaration.m_return_type != null) ? new return_type (p_interface_method_declaration.m_return_type) : null) != null) m_return_type.parent = this;
					if ((children [3] = m_identifier = (p_interface_method_declaration.m_identifier != null) ? new identifier (p_interface_method_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [4] = m_type_parameter_list_optional = (p_interface_method_declaration.m_type_parameter_list_optional != null) ? new type_parameter_list_optional (p_interface_method_declaration.m_type_parameter_list_optional) : null) != null) m_type_parameter_list_optional.parent = this;
					if ((children [5] = m_lrb = (p_interface_method_declaration.m_lrb != null) ? new SyntaxTreeToken (p_interface_method_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [6] = m_formal_parameter_list_optional = (p_interface_method_declaration.m_formal_parameter_list_optional != null) ? new formal_parameter_list_optional (p_interface_method_declaration.m_formal_parameter_list_optional) : null) != null) m_formal_parameter_list_optional.parent = this;
					if ((children [7] = m_rrb = (p_interface_method_declaration.m_rrb != null) ? new SyntaxTreeToken (p_interface_method_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [8] = m_type_parameter_constraints_clauses_optional = (p_interface_method_declaration.m_type_parameter_constraints_clauses_optional != null) ? new type_parameter_constraints_clauses_optional (p_interface_method_declaration.m_type_parameter_constraints_clauses_optional) : null) != null) m_type_parameter_constraints_clauses_optional.parent = this;
					if ((children [9] = m_semicolon = (p_interface_method_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_interface_method_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interface_method_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interface_method_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_new_optional?.Dispose ();
			m_return_type?.Dispose ();
			m_identifier?.Dispose ();
			m_type_parameter_list_optional?.Dispose ();
			m_lrb?.Dispose ();
			m_formal_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_type_parameter_constraints_clauses_optional?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interface-method-declaration

		// Content changing function(s) associated with production(s) of syntax rule interface-method-declaration

		//
		// Content changing function associated with following production(s)
		// interface-method-declaration -> attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public void change(attributes_optional p_attributes_optional, new_optional p_new_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_interface_method_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 10);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_new_optional = p_new_optional;
			children [2] = m_return_type = p_return_type;
			children [3] = m_identifier = p_identifier;
			children [4] = m_type_parameter_list_optional = p_type_parameter_list_optional;
			children [5] = m_lrb = p_token;
			children [6] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children [7] = m_rrb = p_token_1;
			children [8] = m_type_parameter_constraints_clauses_optional = p_type_parameter_constraints_clauses_optional;
			children [9] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interface-method-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_new_optional != null) && m_new_optional.checkInclusion (element) ||
				(m_return_type != null) && m_return_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_type_parameter_list_optional != null) && m_type_parameter_list_optional.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_formal_parameter_list_optional != null) && m_formal_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_type_parameter_constraints_clauses_optional != null) && m_type_parameter_constraints_clauses_optional.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interface-method-declaration

		//
		// emit production tree node associated with any production of syntax rule interface-method-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interface_method_declaration_1:
					// emit syntax tree node associated with production
					// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_new_optional.Emit (depth - 1);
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
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interface-method-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interface_method_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interface_method_declaration_1:
					// emit syntax tree node associated with production
					// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_new_optional.EmitProductionTree (depth - 1);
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
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interface-method-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interface-method-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interface_method_declaration.production_kind kind = (interface_method_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interface_method_declaration.production_kind.g_interface_method_declaration_1:
					// traverse syntax tree node associated with production
					// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

						m_attributes_optional.Visit (visitor, appData);
						m_new_optional.Visit (visitor, appData);
						m_return_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_type_parameter_list_optional.Visit (visitor, appData);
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
			m_new_optional?.reparent (this);
			m_return_type?.reparent (this);
			m_identifier?.reparent (this);
			m_type_parameter_list_optional?.reparent (this);
			m_lrb?.reparent (this);
			m_formal_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_type_parameter_constraints_clauses_optional?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interface-method-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_new_optional = null;
			m_return_type = null;
			m_identifier = null;
			m_type_parameter_list_optional = null;
			m_lrb = null;
			m_formal_parameter_list_optional = null;
			m_rrb = null;
			m_type_parameter_constraints_clauses_optional = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interface-method-declaration

		// counter of all nodes associated with syntax rule interface-method-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interface-method-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_new_optional")] public new_optional m_new_optional { get; private set; }
		[DataMember (Name = "m_return_type")] public return_type m_return_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_type_parameter_list_optional")] public type_parameter_list_optional m_type_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_formal_parameter_list_optional")] public formal_parameter_list_optional m_formal_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_type_parameter_constraints_clauses_optional")] public type_parameter_constraints_clauses_optional m_type_parameter_constraints_clauses_optional { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interface-method-declaration

		// delegate function (callback) prototype associated with syntax rule interface-method-declaration
		public delegate bool interface_method_declaration_Callback (SyntaxTreeCallbackReason reason, interface_method_declaration.production_kind kind, interface_method_declaration p_interface_method_declaration);

		// event associated with syntax rule interface-method-declaration
		public event interface_method_declaration_Callback interface_method_declaration_Event;

		// event trigger associated with syntax rule interface-method-declaration
		public bool Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason reason, interface_method_declaration.production_kind kind, interface_method_declaration p_interface_method_declaration)
		{
			bool? status = interface_method_declaration_Event?.Invoke (reason, kind, p_interface_method_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interface-method-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule interface-method-declaration
		//

		public void Traverse (interface_method_declaration p_interface_method_declaration)
		{
			if (p_interface_method_declaration.isLocked())
				return;
			p_interface_method_declaration.dolock();
			interface_method_declaration.production_kind kind = (interface_method_declaration.production_kind) p_interface_method_declaration.kind;
			p_interface_method_declaration.turn_reset ();
			if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interface_method_declaration))
			switch (kind)
			{
				case interface_method_declaration.production_kind.g_interface_method_declaration_1:
					// traverse syntax tree node associated with production
					// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_attributes_optional);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_new_optional);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_return_type);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_identifier);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_type_parameter_list_optional);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_formal_parameter_list_optional);
					p_interface_method_declaration.turn_inc ();
					if (Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration))
						Traverse (p_interface_method_declaration.m_type_parameter_constraints_clauses_optional);
					p_interface_method_declaration.turn_inc ();
					Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interface_method_declaration);
				break;
			}
			Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interface_method_declaration);
			p_interface_method_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interface-method-declaration
		//

		public void TraverseCommon (interface_method_declaration p_interface_method_declaration)
		{
			interface_method_declaration.production_kind kind = (interface_method_declaration.production_kind) p_interface_method_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interface_method_declaration))
			switch (kind)
			{
				case interface_method_declaration.production_kind.g_interface_method_declaration_1:
					// traverse syntax tree node associated with production
					// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

						TraverseCommon (p_interface_method_declaration.m_attributes_optional);
						TraverseCommon (p_interface_method_declaration.m_new_optional);
						TraverseCommon (p_interface_method_declaration.m_return_type);
						TraverseCommon (p_interface_method_declaration.m_identifier);
						TraverseCommon (p_interface_method_declaration.m_type_parameter_list_optional);
						TraverseCommon (p_interface_method_declaration.m_lrb);
						TraverseCommon (p_interface_method_declaration.m_formal_parameter_list_optional);
						TraverseCommon (p_interface_method_declaration.m_rrb);
						TraverseCommon (p_interface_method_declaration.m_type_parameter_constraints_clauses_optional);
						TraverseCommon (p_interface_method_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interface_method_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interface-method-declaration

		//
		// create syntax tree node associated with production
		// interface-method-declaration: attributes-optional new-optional return-type identifier type-parameter-list-optional '(' formal-parameter-list-optional ')' type-parameter-constraints-clauses-optional ';'

		//

		public interface_method_declaration interface_method_declaration_1 (attributes_optional p_attributes_optional, new_optional p_new_optional, return_type p_return_type, identifier p_identifier, type_parameter_list_optional p_type_parameter_list_optional, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, type_parameter_constraints_clauses_optional p_type_parameter_constraints_clauses_optional, SyntaxTreeToken p_token_2)
		{
			interface_method_declaration p_interface_method_declaration_ref = new interface_method_declaration(p_attributes_optional, p_new_optional, p_return_type, p_identifier, p_type_parameter_list_optional, p_token, p_formal_parameter_list_optional, p_token_1, p_type_parameter_constraints_clauses_optional, p_token_2);
			p_attributes_optional.parent = p_interface_method_declaration_ref;
			p_new_optional.parent = p_interface_method_declaration_ref;
			p_return_type.parent = p_interface_method_declaration_ref;
			p_identifier.parent = p_interface_method_declaration_ref;
			p_type_parameter_list_optional.parent = p_interface_method_declaration_ref;
			p_token.parent = p_interface_method_declaration_ref;
			p_formal_parameter_list_optional.parent = p_interface_method_declaration_ref;
			p_token_1.parent = p_interface_method_declaration_ref;
			p_type_parameter_constraints_clauses_optional.parent = p_interface_method_declaration_ref;
			p_token_2.parent = p_interface_method_declaration_ref;
			Raise_interface_method_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interface_method_declaration.production_kind.g_interface_method_declaration_1, p_interface_method_declaration_ref);
			return p_interface_method_declaration_ref;
		}
		#endregion
	};
}
