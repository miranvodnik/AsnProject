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
	// class associated with syntax rule field-declaration
	//

	[DataContract]
	public class	field_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule field-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule field-declaration
		{
			g_field_declaration_1 = 1,	// attributes-optional field-modifiers-optional type variable-declarators ';'

		};
		#endregion
		#region production markers associated with the syntax rule field-declaration

		// markers associated with production: field-declaration -> attributes-optional field-modifiers-optional type variable-declarators ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_field_modifiers_optional,
			m_type,
			m_variable_declarators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule field-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule field-declaration

		//
		// Constructor associated with the following production(s)
		// field-declaration -> attributes-optional field-modifiers-optional type variable-declarators ';'

		//

		public field_declaration (attributes_optional p_attributes_optional, field_modifiers_optional p_field_modifiers_optional, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token) : base ((uint) ProductionID._field_declaration_ID, (uint) production_kind.g_field_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_field_modifiers_optional = p_field_modifiers_optional;
			children[2] = m_type = p_type;
			children[3] = m_variable_declarators = p_variable_declarators;
			children[4] = m_semicolon = p_token;
		}

		public field_declaration () { }

		// Copy constructor

		public field_declaration (field_declaration p_field_declaration) : base (p_field_declaration.id, p_field_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_field_declaration.appInfo;
			switch ((production_kind) p_field_declaration.kind)
			{
				case production_kind.g_field_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_attributes_optional = (p_field_declaration.m_attributes_optional != null) ? new attributes_optional (p_field_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_field_modifiers_optional = (p_field_declaration.m_field_modifiers_optional != null) ? new field_modifiers_optional (p_field_declaration.m_field_modifiers_optional) : null) != null) m_field_modifiers_optional.parent = this;
					if ((children [2] = m_type = (p_field_declaration.m_type != null) ? new type (p_field_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_variable_declarators = (p_field_declaration.m_variable_declarators != null) ? new variable_declarators (p_field_declaration.m_variable_declarators) : null) != null) m_variable_declarators.parent = this;
					if ((children [4] = m_semicolon = (p_field_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_field_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "field_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new field_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_field_modifiers_optional?.Dispose ();
			m_type?.Dispose ();
			m_variable_declarators?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule field-declaration

		// Content changing function(s) associated with production(s) of syntax rule field-declaration

		//
		// Content changing function associated with following production(s)
		// field-declaration -> attributes-optional field-modifiers-optional type variable-declarators ';'

		//

		public void change(attributes_optional p_attributes_optional, field_modifiers_optional p_field_modifiers_optional, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_field_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_field_modifiers_optional = p_field_modifiers_optional;
			children [2] = m_type = p_type;
			children [3] = m_variable_declarators = p_variable_declarators;
			children [4] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule field-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_field_modifiers_optional != null) && m_field_modifiers_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_variable_declarators != null) && m_variable_declarators.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule field-declaration

		//
		// emit production tree node associated with any production of syntax rule field-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_field_declaration_1:
					// emit syntax tree node associated with production
					// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_field_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_variable_declarators.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule field-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "field_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_field_declaration_1:
					// emit syntax tree node associated with production
					// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_field_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_variable_declarators.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule field-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule field-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			field_declaration.production_kind kind = (field_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case field_declaration.production_kind.g_field_declaration_1:
					// traverse syntax tree node associated with production
					// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

						m_attributes_optional.Visit (visitor, appData);
						m_field_modifiers_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_variable_declarators.Visit (visitor, appData);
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
			m_field_modifiers_optional?.reparent (this);
			m_type?.reparent (this);
			m_variable_declarators?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule field-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_field_modifiers_optional = null;
			m_type = null;
			m_variable_declarators = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule field-declaration

		// counter of all nodes associated with syntax rule field-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule field-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_field_modifiers_optional")] public field_modifiers_optional m_field_modifiers_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_variable_declarators")] public variable_declarators m_variable_declarators { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule field-declaration

		// delegate function (callback) prototype associated with syntax rule field-declaration
		public delegate bool field_declaration_Callback (SyntaxTreeCallbackReason reason, field_declaration.production_kind kind, field_declaration p_field_declaration);

		// event associated with syntax rule field-declaration
		public event field_declaration_Callback field_declaration_Event;

		// event trigger associated with syntax rule field-declaration
		public bool Raise_field_declaration_Event (SyntaxTreeCallbackReason reason, field_declaration.production_kind kind, field_declaration p_field_declaration)
		{
			bool? status = field_declaration_Event?.Invoke (reason, kind, p_field_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule field-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule field-declaration
		//

		public void Traverse (field_declaration p_field_declaration)
		{
			if (p_field_declaration.isLocked())
				return;
			p_field_declaration.dolock();
			field_declaration.production_kind kind = (field_declaration.production_kind) p_field_declaration.kind;
			p_field_declaration.turn_reset ();
			if (Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_field_declaration))
			switch (kind)
			{
				case field_declaration.production_kind.g_field_declaration_1:
					// traverse syntax tree node associated with production
					// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

					if (Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_declaration))
						Traverse (p_field_declaration.m_attributes_optional);
					p_field_declaration.turn_inc ();
					if (Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_declaration))
						Traverse (p_field_declaration.m_field_modifiers_optional);
					p_field_declaration.turn_inc ();
					if (Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_declaration))
						Traverse (p_field_declaration.m_type);
					p_field_declaration.turn_inc ();
					if (Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_declaration))
						Traverse (p_field_declaration.m_variable_declarators);
					p_field_declaration.turn_inc ();
					Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_declaration);
				break;
			}
			Raise_field_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_field_declaration);
			p_field_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule field-declaration
		//

		public void TraverseCommon (field_declaration p_field_declaration)
		{
			field_declaration.production_kind kind = (field_declaration.production_kind) p_field_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_field_declaration))
			switch (kind)
			{
				case field_declaration.production_kind.g_field_declaration_1:
					// traverse syntax tree node associated with production
					// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

						TraverseCommon (p_field_declaration.m_attributes_optional);
						TraverseCommon (p_field_declaration.m_field_modifiers_optional);
						TraverseCommon (p_field_declaration.m_type);
						TraverseCommon (p_field_declaration.m_variable_declarators);
						TraverseCommon (p_field_declaration.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_field_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule field-declaration

		//
		// create syntax tree node associated with production
		// field-declaration: attributes-optional field-modifiers-optional type variable-declarators ';'

		//

		public field_declaration field_declaration_1 (attributes_optional p_attributes_optional, field_modifiers_optional p_field_modifiers_optional, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token)
		{
			field_declaration p_field_declaration_ref = new field_declaration(p_attributes_optional, p_field_modifiers_optional, p_type, p_variable_declarators, p_token);
			p_attributes_optional.parent = p_field_declaration_ref;
			p_field_modifiers_optional.parent = p_field_declaration_ref;
			p_type.parent = p_field_declaration_ref;
			p_variable_declarators.parent = p_field_declaration_ref;
			p_token.parent = p_field_declaration_ref;
			Raise_field_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_declaration.production_kind.g_field_declaration_1, p_field_declaration_ref);
			return p_field_declaration_ref;
		}
		#endregion
	};
}
