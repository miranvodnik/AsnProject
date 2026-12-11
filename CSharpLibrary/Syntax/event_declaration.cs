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
	// class associated with syntax rule event-declaration
	//

	[DataContract]
	public class	event_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule event-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule event-declaration
		{
			g_event_declaration_1 = 1,	// attributes-optional event-modifiers-optional event type variable-declarators ';'

			g_event_declaration_2 = 2,	// attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

		};
		#endregion
		#region production markers associated with the syntax rule event-declaration

		// markers associated with production: event-declaration -> attributes-optional event-modifiers-optional event type variable-declarators ';'

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_event_modifiers_optional,
			m_type,
			m_variable_declarators,
			final
		};

		// markers associated with production: event-declaration -> attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

		public enum production_marker_2 : ushort
		{
			m_attributes_optional,
			m_event_modifiers_optional,
			m_type,
			m_member_name,
			m_event_accessor_declarations,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule event-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule event-declaration

		//
		// Constructor associated with the following production(s)
		// event-declaration -> attributes-optional event-modifiers-optional event type variable-declarators ';'

		//

		public event_declaration (attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._event_declaration_ID, (uint) production_kind.g_event_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_event_modifiers_optional = p_event_modifiers_optional;
			children[2] = m_event = p_token;
			children[3] = m_type = p_type;
			children[4] = m_variable_declarators = p_variable_declarators;
			children[5] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// event-declaration -> attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

		//

		public event_declaration (attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, member_name p_member_name, SyntaxTreeToken p_token_1, event_accessor_declarations p_event_accessor_declarations, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._event_declaration_ID, (uint) production_kind.g_event_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_event_modifiers_optional = p_event_modifiers_optional;
			children[2] = m_event = p_token;
			children[3] = m_type = p_type;
			children[4] = m_member_name = p_member_name;
			children[5] = m_lcb = p_token_1;
			children[6] = m_event_accessor_declarations = p_event_accessor_declarations;
			children[7] = m_rcb = p_token_2;
		}

		public event_declaration () { }

		// Copy constructor

		public event_declaration (event_declaration p_event_declaration) : base (p_event_declaration.id, p_event_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_event_declaration.appInfo;
			switch ((production_kind) p_event_declaration.kind)
			{
				case production_kind.g_event_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_event_declaration.m_attributes_optional != null) ? new attributes_optional (p_event_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_event_modifiers_optional = (p_event_declaration.m_event_modifiers_optional != null) ? new event_modifiers_optional (p_event_declaration.m_event_modifiers_optional) : null) != null) m_event_modifiers_optional.parent = this;
					if ((children [2] = m_event = (p_event_declaration.m_event != null) ? new SyntaxTreeToken (p_event_declaration.m_event) : null) != null) m_event.parent = this;
					if ((children [3] = m_type = (p_event_declaration.m_type != null) ? new type (p_event_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [4] = m_variable_declarators = (p_event_declaration.m_variable_declarators != null) ? new variable_declarators (p_event_declaration.m_variable_declarators) : null) != null) m_variable_declarators.parent = this;
					if ((children [5] = m_semicolon = (p_event_declaration.m_semicolon != null) ? new SyntaxTreeToken (p_event_declaration.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_event_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
					if ((children [0] = m_attributes_optional = (p_event_declaration.m_attributes_optional != null) ? new attributes_optional (p_event_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_event_modifiers_optional = (p_event_declaration.m_event_modifiers_optional != null) ? new event_modifiers_optional (p_event_declaration.m_event_modifiers_optional) : null) != null) m_event_modifiers_optional.parent = this;
					if ((children [2] = m_event = (p_event_declaration.m_event != null) ? new SyntaxTreeToken (p_event_declaration.m_event) : null) != null) m_event.parent = this;
					if ((children [3] = m_type = (p_event_declaration.m_type != null) ? new type (p_event_declaration.m_type) : null) != null) m_type.parent = this;
					if ((children [4] = m_member_name = (p_event_declaration.m_member_name != null) ? new member_name (p_event_declaration.m_member_name) : null) != null) m_member_name.parent = this;
					if ((children [5] = m_lcb = (p_event_declaration.m_lcb != null) ? new SyntaxTreeToken (p_event_declaration.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [6] = m_event_accessor_declarations = (p_event_declaration.m_event_accessor_declarations != null) ? new event_accessor_declarations (p_event_declaration.m_event_accessor_declarations) : null) != null) m_event_accessor_declarations.parent = this;
					if ((children [7] = m_rcb = (p_event_declaration.m_rcb != null) ? new SyntaxTreeToken (p_event_declaration.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "event_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new event_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_event_modifiers_optional?.Dispose ();
			m_event?.Dispose ();
			m_type?.Dispose ();
			m_variable_declarators?.Dispose ();
			m_semicolon?.Dispose ();
			m_member_name?.Dispose ();
			m_lcb?.Dispose ();
			m_event_accessor_declarations?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule event-declaration

		// Content changing function(s) associated with production(s) of syntax rule event-declaration

		//
		// Content changing function associated with following production(s)
		// event-declaration -> attributes-optional event-modifiers-optional event type variable-declarators ';'

		//

		public void change(attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_event_modifiers_optional = p_event_modifiers_optional;
			children [2] = m_event = p_token;
			children [3] = m_type = p_type;
			children [4] = m_variable_declarators = p_variable_declarators;
			children [5] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// event-declaration -> attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

		//

		public void change(attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, member_name p_member_name, SyntaxTreeToken p_token_1, event_accessor_declarations p_event_accessor_declarations, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_event_modifiers_optional = p_event_modifiers_optional;
			children [2] = m_event = p_token;
			children [3] = m_type = p_type;
			children [4] = m_member_name = p_member_name;
			children [5] = m_lcb = p_token_1;
			children [6] = m_event_accessor_declarations = p_event_accessor_declarations;
			children [7] = m_rcb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule event-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_event_modifiers_optional != null) && m_event_modifiers_optional.checkInclusion (element) ||
				(m_event != null) && m_event.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_variable_declarators != null) && m_variable_declarators.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_member_name != null) && m_member_name.checkInclusion (element) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_event_accessor_declarations != null) && m_event_accessor_declarations.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule event-declaration

		//
		// emit production tree node associated with any production of syntax rule event-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_event_declaration_1:
					// emit syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_event_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_event.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_variable_declarators.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_event_declaration_2:
					// emit syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_event_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_event.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_member_name.Emit (depth - 1);
					s += " ";
					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_event_accessor_declarations.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule event-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "event_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_event_declaration_1:
					// emit syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_event_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "event";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_variable_declarators.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_event_declaration_2:
					// emit syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_event_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "event";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_member_name.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lcb";
					s += ' ';
					s += m_event_accessor_declarations.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule event-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule event-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			event_declaration.production_kind kind = (event_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case event_declaration.production_kind.g_event_declaration_1:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

						m_attributes_optional.Visit (visitor, appData);
						m_event_modifiers_optional.Visit (visitor, appData);
						m_event.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_variable_declarators.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case event_declaration.production_kind.g_event_declaration_2:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

						m_attributes_optional.Visit (visitor, appData);
						m_event_modifiers_optional.Visit (visitor, appData);
						m_event.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_member_name.Visit (visitor, appData);
						m_lcb.Visit (visitor, appData);
						m_event_accessor_declarations.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_event_modifiers_optional?.reparent (this);
			m_event?.reparent (this);
			m_type?.reparent (this);
			m_variable_declarators?.reparent (this);
			m_semicolon?.reparent (this);
			m_member_name?.reparent (this);
			m_lcb?.reparent (this);
			m_event_accessor_declarations?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule event-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_event_modifiers_optional = null;
			m_event = null;
			m_type = null;
			m_variable_declarators = null;
			m_semicolon = null;
			m_member_name = null;
			m_lcb = null;
			m_event_accessor_declarations = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule event-declaration

		// counter of all nodes associated with syntax rule event-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule event-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_event_modifiers_optional")] public event_modifiers_optional m_event_modifiers_optional { get; private set; }
		[DataMember (Name = "m_event")] public SyntaxTreeToken m_event { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_variable_declarators")] public variable_declarators m_variable_declarators { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_member_name")] public member_name m_member_name { get; private set; }
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_event_accessor_declarations")] public event_accessor_declarations m_event_accessor_declarations { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule event-declaration

		// delegate function (callback) prototype associated with syntax rule event-declaration
		public delegate bool event_declaration_Callback (SyntaxTreeCallbackReason reason, event_declaration.production_kind kind, event_declaration p_event_declaration);

		// event associated with syntax rule event-declaration
		public event event_declaration_Callback event_declaration_Event;

		// event trigger associated with syntax rule event-declaration
		public bool Raise_event_declaration_Event (SyntaxTreeCallbackReason reason, event_declaration.production_kind kind, event_declaration p_event_declaration)
		{
			bool? status = event_declaration_Event?.Invoke (reason, kind, p_event_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule event-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule event-declaration
		//

		public void Traverse (event_declaration p_event_declaration)
		{
			if (p_event_declaration.isLocked())
				return;
			p_event_declaration.dolock();
			event_declaration.production_kind kind = (event_declaration.production_kind) p_event_declaration.kind;
			p_event_declaration.turn_reset ();
			if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_event_declaration))
			switch (kind)
			{
				case event_declaration.production_kind.g_event_declaration_1:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_attributes_optional);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_event_modifiers_optional);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_type);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_variable_declarators);
					p_event_declaration.turn_inc ();
					Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration);
				break;
				case event_declaration.production_kind.g_event_declaration_2:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_attributes_optional);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_event_modifiers_optional);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_type);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_member_name);
					p_event_declaration.turn_inc ();
					if (Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration))
						Traverse (p_event_declaration.m_event_accessor_declarations);
					p_event_declaration.turn_inc ();
					Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_declaration);
				break;
			}
			Raise_event_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_event_declaration);
			p_event_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule event-declaration
		//

		public void TraverseCommon (event_declaration p_event_declaration)
		{
			event_declaration.production_kind kind = (event_declaration.production_kind) p_event_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_event_declaration))
			switch (kind)
			{
				case event_declaration.production_kind.g_event_declaration_1:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

						TraverseCommon (p_event_declaration.m_attributes_optional);
						TraverseCommon (p_event_declaration.m_event_modifiers_optional);
						TraverseCommon (p_event_declaration.m_event);
						TraverseCommon (p_event_declaration.m_type);
						TraverseCommon (p_event_declaration.m_variable_declarators);
						TraverseCommon (p_event_declaration.m_semicolon);
				break;
				case event_declaration.production_kind.g_event_declaration_2:
					// traverse syntax tree node associated with production
					// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

						TraverseCommon (p_event_declaration.m_attributes_optional);
						TraverseCommon (p_event_declaration.m_event_modifiers_optional);
						TraverseCommon (p_event_declaration.m_event);
						TraverseCommon (p_event_declaration.m_type);
						TraverseCommon (p_event_declaration.m_member_name);
						TraverseCommon (p_event_declaration.m_lcb);
						TraverseCommon (p_event_declaration.m_event_accessor_declarations);
						TraverseCommon (p_event_declaration.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_event_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule event-declaration

		//
		// create syntax tree node associated with production
		// event-declaration: attributes-optional event-modifiers-optional event type variable-declarators ';'

		//

		public event_declaration event_declaration_1 (attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, variable_declarators p_variable_declarators, SyntaxTreeToken p_token_1)
		{
			event_declaration p_event_declaration_ref = new event_declaration(p_attributes_optional, p_event_modifiers_optional, p_token, p_type, p_variable_declarators, p_token_1);
			p_attributes_optional.parent = p_event_declaration_ref;
			p_event_modifiers_optional.parent = p_event_declaration_ref;
			p_token.parent = p_event_declaration_ref;
			p_type.parent = p_event_declaration_ref;
			p_variable_declarators.parent = p_event_declaration_ref;
			p_token_1.parent = p_event_declaration_ref;
			Raise_event_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_declaration.production_kind.g_event_declaration_1, p_event_declaration_ref);
			return p_event_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// event-declaration: attributes-optional event-modifiers-optional event type member-name '{' event-accessor-declarations '}'

		//

		public event_declaration event_declaration_2 (attributes_optional p_attributes_optional, event_modifiers_optional p_event_modifiers_optional, SyntaxTreeToken p_token, type p_type, member_name p_member_name, SyntaxTreeToken p_token_1, event_accessor_declarations p_event_accessor_declarations, SyntaxTreeToken p_token_2)
		{
			event_declaration p_event_declaration_ref = new event_declaration(p_attributes_optional, p_event_modifiers_optional, p_token, p_type, p_member_name, p_token_1, p_event_accessor_declarations, p_token_2);
			p_attributes_optional.parent = p_event_declaration_ref;
			p_event_modifiers_optional.parent = p_event_declaration_ref;
			p_token.parent = p_event_declaration_ref;
			p_type.parent = p_event_declaration_ref;
			p_member_name.parent = p_event_declaration_ref;
			p_token_1.parent = p_event_declaration_ref;
			p_event_accessor_declarations.parent = p_event_declaration_ref;
			p_token_2.parent = p_event_declaration_ref;
			Raise_event_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_declaration.production_kind.g_event_declaration_2, p_event_declaration_ref);
			return p_event_declaration_ref;
		}
		#endregion
	};
}
