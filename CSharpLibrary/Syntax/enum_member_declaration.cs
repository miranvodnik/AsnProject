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
	// class associated with syntax rule enum-member-declaration
	//

	[DataContract]
	public class	enum_member_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-member-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-member-declaration
		{
			g_enum_member_declaration_1 = 1,	// attributes-optional identifier

			g_enum_member_declaration_2 = 2,	// attributes-optional identifier '=' constant-expression

		};
		#endregion
		#region production markers associated with the syntax rule enum-member-declaration

		// markers associated with production: enum-member-declaration -> attributes-optional identifier

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_identifier,
			final
		};

		// markers associated with production: enum-member-declaration -> attributes-optional identifier '=' constant-expression

		public enum production_marker_2 : ushort
		{
			m_attributes_optional,
			m_identifier,
			m_constant_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-member-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule enum-member-declaration

		//
		// Constructor associated with the following production(s)
		// enum-member-declaration -> attributes-optional identifier

		//

		public enum_member_declaration (attributes_optional p_attributes_optional, identifier p_identifier) : base ((uint) ProductionID._enum_member_declaration_ID, (uint) production_kind.g_enum_member_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_identifier = p_identifier;
		}

		//
		// Constructor associated with the following production(s)
		// enum-member-declaration -> attributes-optional identifier '=' constant-expression

		//

		public enum_member_declaration (attributes_optional p_attributes_optional, identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression) : base ((uint) ProductionID._enum_member_declaration_ID, (uint) production_kind.g_enum_member_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_identifier = p_identifier;
			children[2] = m_equ_op = p_token;
			children[3] = m_constant_expression = p_constant_expression;
		}

		public enum_member_declaration () { }

		// Copy constructor

		public enum_member_declaration (enum_member_declaration p_enum_member_declaration) : base (p_enum_member_declaration.id, p_enum_member_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_member_declaration.appInfo;
			switch ((production_kind) p_enum_member_declaration.kind)
			{
				case production_kind.g_enum_member_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_attributes_optional = (p_enum_member_declaration.m_attributes_optional != null) ? new attributes_optional (p_enum_member_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_identifier = (p_enum_member_declaration.m_identifier != null) ? new identifier (p_enum_member_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				case production_kind.g_enum_member_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_enum_member_declaration.m_attributes_optional != null) ? new attributes_optional (p_enum_member_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_identifier = (p_enum_member_declaration.m_identifier != null) ? new identifier (p_enum_member_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [2] = m_equ_op = (p_enum_member_declaration.m_equ_op != null) ? new SyntaxTreeToken (p_enum_member_declaration.m_equ_op) : null) != null) m_equ_op.parent = this;
					if ((children [3] = m_constant_expression = (p_enum_member_declaration.m_constant_expression != null) ? new constant_expression (p_enum_member_declaration.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_member_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_member_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_identifier?.Dispose ();
			m_equ_op?.Dispose ();
			m_constant_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-member-declaration

		// Content changing function(s) associated with production(s) of syntax rule enum-member-declaration

		//
		// Content changing function associated with following production(s)
		// enum-member-declaration -> attributes-optional identifier

		//

		public void change(attributes_optional p_attributes_optional, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_member_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// enum-member-declaration -> attributes-optional identifier '=' constant-expression

		//

		public void change(attributes_optional p_attributes_optional, identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_enum_member_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_identifier = p_identifier;
			children [2] = m_equ_op = p_token;
			children [3] = m_constant_expression = p_constant_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-member-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-member-declaration

		//
		// emit production tree node associated with any production of syntax rule enum-member-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_enum_member_declaration_1:
					// emit syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
				case production_kind.g_enum_member_declaration_2:
					// emit syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier '=' constant-expression

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
					s += " ";
					s += m_constant_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-member-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "enum_member_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_enum_member_declaration_1:
					// emit syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_enum_member_declaration_2:
					// emit syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier '=' constant-expression

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "equ_op";
					s += ' ';
					s += m_constant_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-member-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			enum_member_declaration.production_kind kind = (enum_member_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case enum_member_declaration.production_kind.g_enum_member_declaration_1:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier

						m_attributes_optional.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
				break;
				case enum_member_declaration.production_kind.g_enum_member_declaration_2:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier '=' constant-expression

						m_attributes_optional.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
						m_constant_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_identifier?.reparent (this);
			m_equ_op?.reparent (this);
			m_constant_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule enum-member-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_identifier = null;
			m_equ_op = null;
			m_constant_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-member-declaration

		// counter of all nodes associated with syntax rule enum-member-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-member-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-member-declaration

		// delegate function (callback) prototype associated with syntax rule enum-member-declaration
		public delegate bool enum_member_declaration_Callback (SyntaxTreeCallbackReason reason, enum_member_declaration.production_kind kind, enum_member_declaration p_enum_member_declaration);

		// event associated with syntax rule enum-member-declaration
		public event enum_member_declaration_Callback enum_member_declaration_Event;

		// event trigger associated with syntax rule enum-member-declaration
		public bool Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason reason, enum_member_declaration.production_kind kind, enum_member_declaration p_enum_member_declaration)
		{
			bool? status = enum_member_declaration_Event?.Invoke (reason, kind, p_enum_member_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-member-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declaration
		//

		public void Traverse (enum_member_declaration p_enum_member_declaration)
		{
			if (p_enum_member_declaration.isLocked())
				return;
			p_enum_member_declaration.dolock();
			enum_member_declaration.production_kind kind = (enum_member_declaration.production_kind) p_enum_member_declaration.kind;
			p_enum_member_declaration.turn_reset ();
			if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_enum_member_declaration))
			switch (kind)
			{
				case enum_member_declaration.production_kind.g_enum_member_declaration_1:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier

					if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration))
						Traverse (p_enum_member_declaration.m_attributes_optional);
					p_enum_member_declaration.turn_inc ();
					if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration))
						Traverse (p_enum_member_declaration.m_identifier);
					p_enum_member_declaration.turn_inc ();
					Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration);
				break;
				case enum_member_declaration.production_kind.g_enum_member_declaration_2:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier '=' constant-expression

					if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration))
						Traverse (p_enum_member_declaration.m_attributes_optional);
					p_enum_member_declaration.turn_inc ();
					if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration))
						Traverse (p_enum_member_declaration.m_identifier);
					p_enum_member_declaration.turn_inc ();
					if (Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration))
						Traverse (p_enum_member_declaration.m_constant_expression);
					p_enum_member_declaration.turn_inc ();
					Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_enum_member_declaration);
				break;
			}
			Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_enum_member_declaration);
			p_enum_member_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-member-declaration
		//

		public void TraverseCommon (enum_member_declaration p_enum_member_declaration)
		{
			enum_member_declaration.production_kind kind = (enum_member_declaration.production_kind) p_enum_member_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_enum_member_declaration))
			switch (kind)
			{
				case enum_member_declaration.production_kind.g_enum_member_declaration_1:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier

						TraverseCommon (p_enum_member_declaration.m_attributes_optional);
						TraverseCommon (p_enum_member_declaration.m_identifier);
				break;
				case enum_member_declaration.production_kind.g_enum_member_declaration_2:
					// traverse syntax tree node associated with production
					// enum-member-declaration: attributes-optional identifier '=' constant-expression

						TraverseCommon (p_enum_member_declaration.m_attributes_optional);
						TraverseCommon (p_enum_member_declaration.m_identifier);
						TraverseCommon (p_enum_member_declaration.m_equ_op);
						TraverseCommon (p_enum_member_declaration.m_constant_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_enum_member_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-member-declaration

		//
		// create syntax tree node associated with production
		// enum-member-declaration: attributes-optional identifier

		//

		public enum_member_declaration enum_member_declaration_1 (attributes_optional p_attributes_optional, identifier p_identifier)
		{
			enum_member_declaration p_enum_member_declaration_ref = new enum_member_declaration(p_attributes_optional, p_identifier);
			p_attributes_optional.parent = p_enum_member_declaration_ref;
			p_identifier.parent = p_enum_member_declaration_ref;
			Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_member_declaration.production_kind.g_enum_member_declaration_1, p_enum_member_declaration_ref);
			return p_enum_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-member-declaration: attributes-optional identifier '=' constant-expression

		//

		public enum_member_declaration enum_member_declaration_2 (attributes_optional p_attributes_optional, identifier p_identifier, SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			enum_member_declaration p_enum_member_declaration_ref = new enum_member_declaration(p_attributes_optional, p_identifier, p_token, p_constant_expression);
			p_attributes_optional.parent = p_enum_member_declaration_ref;
			p_identifier.parent = p_enum_member_declaration_ref;
			p_token.parent = p_enum_member_declaration_ref;
			p_constant_expression.parent = p_enum_member_declaration_ref;
			Raise_enum_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_member_declaration.production_kind.g_enum_member_declaration_2, p_enum_member_declaration_ref);
			return p_enum_member_declaration_ref;
		}
		#endregion
	};
}
