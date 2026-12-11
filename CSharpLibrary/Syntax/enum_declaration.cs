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
	// class associated with syntax rule enum-declaration
	//

	[DataContract]
	public class	enum_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-declaration
		{
			g_enum_declaration_1 = 1,	// attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

		};
		#endregion
		#region production markers associated with the syntax rule enum-declaration

		// markers associated with production: enum-declaration -> attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_enum_modifiers_optional,
			m_identifier,
			m_enum_base_optional,
			m_enum_body,
			m_semicolon_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule enum-declaration

		//
		// Constructor associated with the following production(s)
		// enum-declaration -> attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

		//

		public enum_declaration (attributes_optional p_attributes_optional, enum_modifiers_optional p_enum_modifiers_optional, SyntaxTreeToken p_token, identifier p_identifier, enum_base_optional p_enum_base_optional, enum_body p_enum_body, semicolon_sign_optional p_semicolon_sign_optional) : base ((uint) ProductionID._enum_declaration_ID, (uint) production_kind.g_enum_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_enum_modifiers_optional = p_enum_modifiers_optional;
			children[2] = m_enum = p_token;
			children[3] = m_identifier = p_identifier;
			children[4] = m_enum_base_optional = p_enum_base_optional;
			children[5] = m_enum_body = p_enum_body;
			children[6] = m_semicolon_sign_optional = p_semicolon_sign_optional;
		}

		public enum_declaration () { }

		// Copy constructor

		public enum_declaration (enum_declaration p_enum_declaration) : base (p_enum_declaration.id, p_enum_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_declaration.appInfo;
			switch ((production_kind) p_enum_declaration.kind)
			{
				case production_kind.g_enum_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_attributes_optional = (p_enum_declaration.m_attributes_optional != null) ? new attributes_optional (p_enum_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_enum_modifiers_optional = (p_enum_declaration.m_enum_modifiers_optional != null) ? new enum_modifiers_optional (p_enum_declaration.m_enum_modifiers_optional) : null) != null) m_enum_modifiers_optional.parent = this;
					if ((children [2] = m_enum = (p_enum_declaration.m_enum != null) ? new SyntaxTreeToken (p_enum_declaration.m_enum) : null) != null) m_enum.parent = this;
					if ((children [3] = m_identifier = (p_enum_declaration.m_identifier != null) ? new identifier (p_enum_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [4] = m_enum_base_optional = (p_enum_declaration.m_enum_base_optional != null) ? new enum_base_optional (p_enum_declaration.m_enum_base_optional) : null) != null) m_enum_base_optional.parent = this;
					if ((children [5] = m_enum_body = (p_enum_declaration.m_enum_body != null) ? new enum_body (p_enum_declaration.m_enum_body) : null) != null) m_enum_body.parent = this;
					if ((children [6] = m_semicolon_sign_optional = (p_enum_declaration.m_semicolon_sign_optional != null) ? new semicolon_sign_optional (p_enum_declaration.m_semicolon_sign_optional) : null) != null) m_semicolon_sign_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_enum_modifiers_optional?.Dispose ();
			m_enum?.Dispose ();
			m_identifier?.Dispose ();
			m_enum_base_optional?.Dispose ();
			m_enum_body?.Dispose ();
			m_semicolon_sign_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-declaration

		// Content changing function(s) associated with production(s) of syntax rule enum-declaration

		//
		// Content changing function associated with following production(s)
		// enum-declaration -> attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

		//

		public void change(attributes_optional p_attributes_optional, enum_modifiers_optional p_enum_modifiers_optional, SyntaxTreeToken p_token, identifier p_identifier, enum_base_optional p_enum_base_optional, enum_body p_enum_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_enum_modifiers_optional = p_enum_modifiers_optional;
			children [2] = m_enum = p_token;
			children [3] = m_identifier = p_identifier;
			children [4] = m_enum_base_optional = p_enum_base_optional;
			children [5] = m_enum_body = p_enum_body;
			children [6] = m_semicolon_sign_optional = p_semicolon_sign_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_enum_modifiers_optional != null) && m_enum_modifiers_optional.checkInclusion (element) ||
				(m_enum != null) && m_enum.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_enum_base_optional != null) && m_enum_base_optional.checkInclusion (element) ||
				(m_enum_body != null) && m_enum_body.checkInclusion (element) ||
				(m_semicolon_sign_optional != null) && m_semicolon_sign_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-declaration

		//
		// emit production tree node associated with any production of syntax rule enum-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_enum_declaration_1:
					// emit syntax tree node associated with production
					// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_enum_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_enum.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_enum_base_optional.Emit (depth - 1);
					s += " ";
					s += m_enum_body.Emit (depth - 1);
					s += " ";
					s += m_semicolon_sign_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "enum_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_enum_declaration_1:
					// emit syntax tree node associated with production
					// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_enum_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "enum";
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_enum_base_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_enum_body.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_semicolon_sign_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			enum_declaration.production_kind kind = (enum_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case enum_declaration.production_kind.g_enum_declaration_1:
					// traverse syntax tree node associated with production
					// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

						m_attributes_optional.Visit (visitor, appData);
						m_enum_modifiers_optional.Visit (visitor, appData);
						m_enum.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_enum_base_optional.Visit (visitor, appData);
						m_enum_body.Visit (visitor, appData);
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
			m_enum_modifiers_optional?.reparent (this);
			m_enum?.reparent (this);
			m_identifier?.reparent (this);
			m_enum_base_optional?.reparent (this);
			m_enum_body?.reparent (this);
			m_semicolon_sign_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule enum-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_enum_modifiers_optional = null;
			m_enum = null;
			m_identifier = null;
			m_enum_base_optional = null;
			m_enum_body = null;
			m_semicolon_sign_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-declaration

		// counter of all nodes associated with syntax rule enum-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_enum_modifiers_optional")] public enum_modifiers_optional m_enum_modifiers_optional { get; private set; }
		[DataMember (Name = "m_enum")] public SyntaxTreeToken m_enum { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_enum_base_optional")] public enum_base_optional m_enum_base_optional { get; private set; }
		[DataMember (Name = "m_enum_body")] public enum_body m_enum_body { get; private set; }
		[DataMember (Name = "m_semicolon_sign_optional")] public semicolon_sign_optional m_semicolon_sign_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-declaration

		// delegate function (callback) prototype associated with syntax rule enum-declaration
		public delegate bool enum_declaration_Callback (SyntaxTreeCallbackReason reason, enum_declaration.production_kind kind, enum_declaration p_enum_declaration);

		// event associated with syntax rule enum-declaration
		public event enum_declaration_Callback enum_declaration_Event;

		// event trigger associated with syntax rule enum-declaration
		public bool Raise_enum_declaration_Event (SyntaxTreeCallbackReason reason, enum_declaration.production_kind kind, enum_declaration p_enum_declaration)
		{
			bool? status = enum_declaration_Event?.Invoke (reason, kind, p_enum_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule enum-declaration
		//

		public void Traverse (enum_declaration p_enum_declaration)
		{
			if (p_enum_declaration.isLocked())
				return;
			p_enum_declaration.dolock();
			enum_declaration.production_kind kind = (enum_declaration.production_kind) p_enum_declaration.kind;
			p_enum_declaration.turn_reset ();
			if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_enum_declaration))
			switch (kind)
			{
				case enum_declaration.production_kind.g_enum_declaration_1:
					// traverse syntax tree node associated with production
					// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_attributes_optional);
					p_enum_declaration.turn_inc ();
					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_enum_modifiers_optional);
					p_enum_declaration.turn_inc ();
					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_identifier);
					p_enum_declaration.turn_inc ();
					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_enum_base_optional);
					p_enum_declaration.turn_inc ();
					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_enum_body);
					p_enum_declaration.turn_inc ();
					if (Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration))
						Traverse (p_enum_declaration.m_semicolon_sign_optional);
					p_enum_declaration.turn_inc ();
					Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_declaration);
				break;
			}
			Raise_enum_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_enum_declaration);
			p_enum_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-declaration
		//

		public void TraverseCommon (enum_declaration p_enum_declaration)
		{
			enum_declaration.production_kind kind = (enum_declaration.production_kind) p_enum_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_enum_declaration))
			switch (kind)
			{
				case enum_declaration.production_kind.g_enum_declaration_1:
					// traverse syntax tree node associated with production
					// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

						TraverseCommon (p_enum_declaration.m_attributes_optional);
						TraverseCommon (p_enum_declaration.m_enum_modifiers_optional);
						TraverseCommon (p_enum_declaration.m_enum);
						TraverseCommon (p_enum_declaration.m_identifier);
						TraverseCommon (p_enum_declaration.m_enum_base_optional);
						TraverseCommon (p_enum_declaration.m_enum_body);
						TraverseCommon (p_enum_declaration.m_semicolon_sign_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_enum_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-declaration

		//
		// create syntax tree node associated with production
		// enum-declaration: attributes-optional enum-modifiers-optional enum identifier enum-base-optional enum-body semicolon-sign-optional

		//

		public enum_declaration enum_declaration_1 (attributes_optional p_attributes_optional, enum_modifiers_optional p_enum_modifiers_optional, SyntaxTreeToken p_token, identifier p_identifier, enum_base_optional p_enum_base_optional, enum_body p_enum_body, semicolon_sign_optional p_semicolon_sign_optional)
		{
			enum_declaration p_enum_declaration_ref = new enum_declaration(p_attributes_optional, p_enum_modifiers_optional, p_token, p_identifier, p_enum_base_optional, p_enum_body, p_semicolon_sign_optional);
			p_attributes_optional.parent = p_enum_declaration_ref;
			p_enum_modifiers_optional.parent = p_enum_declaration_ref;
			p_token.parent = p_enum_declaration_ref;
			p_identifier.parent = p_enum_declaration_ref;
			p_enum_base_optional.parent = p_enum_declaration_ref;
			p_enum_body.parent = p_enum_declaration_ref;
			p_semicolon_sign_optional.parent = p_enum_declaration_ref;
			Raise_enum_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_declaration.production_kind.g_enum_declaration_1, p_enum_declaration_ref);
			return p_enum_declaration_ref;
		}
		#endregion
	};
}
