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
	// class associated with syntax rule static-constructor-declaration
	//

	[DataContract]
	public class	static_constructor_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule static-constructor-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule static-constructor-declaration
		{
			g_static_constructor_declaration_1 = 1,	// attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

		};
		#endregion
		#region production markers associated with the syntax rule static-constructor-declaration

		// markers associated with production: static-constructor-declaration -> attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_static_constructor_modifiers,
			m_identifier,
			m_static_constructor_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule static-constructor-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule static-constructor-declaration

		//
		// Constructor associated with the following production(s)
		// static-constructor-declaration -> attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

		//

		public static_constructor_declaration (attributes_optional p_attributes_optional, static_constructor_modifiers p_static_constructor_modifiers, identifier p_identifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, static_constructor_body p_static_constructor_body) : base ((uint) ProductionID._static_constructor_declaration_ID, (uint) production_kind.g_static_constructor_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_static_constructor_modifiers = p_static_constructor_modifiers;
			children[2] = m_identifier = p_identifier;
			children[3] = m_lrb = p_token;
			children[4] = m_rrb = p_token_1;
			children[5] = m_static_constructor_body = p_static_constructor_body;
		}

		public static_constructor_declaration () { }

		// Copy constructor

		public static_constructor_declaration (static_constructor_declaration p_static_constructor_declaration) : base (p_static_constructor_declaration.id, p_static_constructor_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_static_constructor_declaration.appInfo;
			switch ((production_kind) p_static_constructor_declaration.kind)
			{
				case production_kind.g_static_constructor_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_attributes_optional = (p_static_constructor_declaration.m_attributes_optional != null) ? new attributes_optional (p_static_constructor_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_static_constructor_modifiers = (p_static_constructor_declaration.m_static_constructor_modifiers != null) ? new static_constructor_modifiers (p_static_constructor_declaration.m_static_constructor_modifiers) : null) != null) m_static_constructor_modifiers.parent = this;
					if ((children [2] = m_identifier = (p_static_constructor_declaration.m_identifier != null) ? new identifier (p_static_constructor_declaration.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [3] = m_lrb = (p_static_constructor_declaration.m_lrb != null) ? new SyntaxTreeToken (p_static_constructor_declaration.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_rrb = (p_static_constructor_declaration.m_rrb != null) ? new SyntaxTreeToken (p_static_constructor_declaration.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [5] = m_static_constructor_body = (p_static_constructor_declaration.m_static_constructor_body != null) ? new static_constructor_body (p_static_constructor_declaration.m_static_constructor_body) : null) != null) m_static_constructor_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "static_constructor_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new static_constructor_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_static_constructor_modifiers?.Dispose ();
			m_identifier?.Dispose ();
			m_lrb?.Dispose ();
			m_rrb?.Dispose ();
			m_static_constructor_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule static-constructor-declaration

		// Content changing function(s) associated with production(s) of syntax rule static-constructor-declaration

		//
		// Content changing function associated with following production(s)
		// static-constructor-declaration -> attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

		//

		public void change(attributes_optional p_attributes_optional, static_constructor_modifiers p_static_constructor_modifiers, identifier p_identifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, static_constructor_body p_static_constructor_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_static_constructor_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_static_constructor_modifiers = p_static_constructor_modifiers;
			children [2] = m_identifier = p_identifier;
			children [3] = m_lrb = p_token;
			children [4] = m_rrb = p_token_1;
			children [5] = m_static_constructor_body = p_static_constructor_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule static-constructor-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_static_constructor_modifiers != null) && m_static_constructor_modifiers.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_static_constructor_body != null) && m_static_constructor_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule static-constructor-declaration

		//
		// emit production tree node associated with any production of syntax rule static-constructor-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_static_constructor_declaration_1:
					// emit syntax tree node associated with production
					// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_static_constructor_modifiers.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_static_constructor_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule static-constructor-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "static_constructor_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_static_constructor_declaration_1:
					// emit syntax tree node associated with production
					// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_static_constructor_modifiers.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_static_constructor_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule static-constructor-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			static_constructor_declaration.production_kind kind = (static_constructor_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case static_constructor_declaration.production_kind.g_static_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

						m_attributes_optional.Visit (visitor, appData);
						m_static_constructor_modifiers.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_static_constructor_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_static_constructor_modifiers?.reparent (this);
			m_identifier?.reparent (this);
			m_lrb?.reparent (this);
			m_rrb?.reparent (this);
			m_static_constructor_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule static-constructor-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_static_constructor_modifiers = null;
			m_identifier = null;
			m_lrb = null;
			m_rrb = null;
			m_static_constructor_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule static-constructor-declaration

		// counter of all nodes associated with syntax rule static-constructor-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule static-constructor-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_static_constructor_modifiers")] public static_constructor_modifiers m_static_constructor_modifiers { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_static_constructor_body")] public static_constructor_body m_static_constructor_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule static-constructor-declaration

		// delegate function (callback) prototype associated with syntax rule static-constructor-declaration
		public delegate bool static_constructor_declaration_Callback (SyntaxTreeCallbackReason reason, static_constructor_declaration.production_kind kind, static_constructor_declaration p_static_constructor_declaration);

		// event associated with syntax rule static-constructor-declaration
		public event static_constructor_declaration_Callback static_constructor_declaration_Event;

		// event trigger associated with syntax rule static-constructor-declaration
		public bool Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason reason, static_constructor_declaration.production_kind kind, static_constructor_declaration p_static_constructor_declaration)
		{
			bool? status = static_constructor_declaration_Event?.Invoke (reason, kind, p_static_constructor_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule static-constructor-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-declaration
		//

		public void Traverse (static_constructor_declaration p_static_constructor_declaration)
		{
			if (p_static_constructor_declaration.isLocked())
				return;
			p_static_constructor_declaration.dolock();
			static_constructor_declaration.production_kind kind = (static_constructor_declaration.production_kind) p_static_constructor_declaration.kind;
			p_static_constructor_declaration.turn_reset ();
			if (Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_static_constructor_declaration))
			switch (kind)
			{
				case static_constructor_declaration.production_kind.g_static_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

					if (Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_declaration))
						Traverse (p_static_constructor_declaration.m_attributes_optional);
					p_static_constructor_declaration.turn_inc ();
					if (Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_declaration))
						Traverse (p_static_constructor_declaration.m_static_constructor_modifiers);
					p_static_constructor_declaration.turn_inc ();
					if (Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_declaration))
						Traverse (p_static_constructor_declaration.m_identifier);
					p_static_constructor_declaration.turn_inc ();
					if (Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_declaration))
						Traverse (p_static_constructor_declaration.m_static_constructor_body);
					p_static_constructor_declaration.turn_inc ();
					Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_static_constructor_declaration);
				break;
			}
			Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_static_constructor_declaration);
			p_static_constructor_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule static-constructor-declaration
		//

		public void TraverseCommon (static_constructor_declaration p_static_constructor_declaration)
		{
			static_constructor_declaration.production_kind kind = (static_constructor_declaration.production_kind) p_static_constructor_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_static_constructor_declaration))
			switch (kind)
			{
				case static_constructor_declaration.production_kind.g_static_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

						TraverseCommon (p_static_constructor_declaration.m_attributes_optional);
						TraverseCommon (p_static_constructor_declaration.m_static_constructor_modifiers);
						TraverseCommon (p_static_constructor_declaration.m_identifier);
						TraverseCommon (p_static_constructor_declaration.m_lrb);
						TraverseCommon (p_static_constructor_declaration.m_rrb);
						TraverseCommon (p_static_constructor_declaration.m_static_constructor_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_static_constructor_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule static-constructor-declaration

		//
		// create syntax tree node associated with production
		// static-constructor-declaration: attributes-optional static-constructor-modifiers identifier '(' ')' static-constructor-body

		//

		public static_constructor_declaration static_constructor_declaration_1 (attributes_optional p_attributes_optional, static_constructor_modifiers p_static_constructor_modifiers, identifier p_identifier, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, static_constructor_body p_static_constructor_body)
		{
			static_constructor_declaration p_static_constructor_declaration_ref = new static_constructor_declaration(p_attributes_optional, p_static_constructor_modifiers, p_identifier, p_token, p_token_1, p_static_constructor_body);
			p_attributes_optional.parent = p_static_constructor_declaration_ref;
			p_static_constructor_modifiers.parent = p_static_constructor_declaration_ref;
			p_identifier.parent = p_static_constructor_declaration_ref;
			p_token.parent = p_static_constructor_declaration_ref;
			p_token_1.parent = p_static_constructor_declaration_ref;
			p_static_constructor_body.parent = p_static_constructor_declaration_ref;
			Raise_static_constructor_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, static_constructor_declaration.production_kind.g_static_constructor_declaration_1, p_static_constructor_declaration_ref);
			return p_static_constructor_declaration_ref;
		}
		#endregion
	};
}
