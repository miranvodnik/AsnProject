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
	// class associated with syntax rule operator-declaration
	//

	[DataContract]
	public class	operator_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule operator-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule operator-declaration
		{
			g_operator_declaration_1 = 1,	// attributes-optional operator-modifiers operator-declarator operator-body

		};
		#endregion
		#region production markers associated with the syntax rule operator-declaration

		// markers associated with production: operator-declaration -> attributes-optional operator-modifiers operator-declarator operator-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_operator_modifiers,
			m_operator_declarator,
			m_operator_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule operator-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule operator-declaration

		//
		// Constructor associated with the following production(s)
		// operator-declaration -> attributes-optional operator-modifiers operator-declarator operator-body

		//

		public operator_declaration (attributes_optional p_attributes_optional, operator_modifiers p_operator_modifiers, operator_declarator p_operator_declarator, operator_body p_operator_body) : base ((uint) ProductionID._operator_declaration_ID, (uint) production_kind.g_operator_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_operator_modifiers = p_operator_modifiers;
			children[2] = m_operator_declarator = p_operator_declarator;
			children[3] = m_operator_body = p_operator_body;
		}

		public operator_declaration () { }

		// Copy constructor

		public operator_declaration (operator_declaration p_operator_declaration) : base (p_operator_declaration.id, p_operator_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_operator_declaration.appInfo;
			switch ((production_kind) p_operator_declaration.kind)
			{
				case production_kind.g_operator_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_operator_declaration.m_attributes_optional != null) ? new attributes_optional (p_operator_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_operator_modifiers = (p_operator_declaration.m_operator_modifiers != null) ? new operator_modifiers (p_operator_declaration.m_operator_modifiers) : null) != null) m_operator_modifiers.parent = this;
					if ((children [2] = m_operator_declarator = (p_operator_declaration.m_operator_declarator != null) ? new operator_declarator (p_operator_declaration.m_operator_declarator) : null) != null) m_operator_declarator.parent = this;
					if ((children [3] = m_operator_body = (p_operator_declaration.m_operator_body != null) ? new operator_body (p_operator_declaration.m_operator_body) : null) != null) m_operator_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "operator_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new operator_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_operator_modifiers?.Dispose ();
			m_operator_declarator?.Dispose ();
			m_operator_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule operator-declaration

		// Content changing function(s) associated with production(s) of syntax rule operator-declaration

		//
		// Content changing function associated with following production(s)
		// operator-declaration -> attributes-optional operator-modifiers operator-declarator operator-body

		//

		public void change(attributes_optional p_attributes_optional, operator_modifiers p_operator_modifiers, operator_declarator p_operator_declarator, operator_body p_operator_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_operator_modifiers = p_operator_modifiers;
			children [2] = m_operator_declarator = p_operator_declarator;
			children [3] = m_operator_body = p_operator_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule operator-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_operator_modifiers != null) && m_operator_modifiers.checkInclusion (element) ||
				(m_operator_declarator != null) && m_operator_declarator.checkInclusion (element) ||
				(m_operator_body != null) && m_operator_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule operator-declaration

		//
		// emit production tree node associated with any production of syntax rule operator-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_operator_declaration_1:
					// emit syntax tree node associated with production
					// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_operator_modifiers.Emit (depth - 1);
					s += " ";
					s += m_operator_declarator.Emit (depth - 1);
					s += " ";
					s += m_operator_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule operator-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "operator_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_operator_declaration_1:
					// emit syntax tree node associated with production
					// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_operator_modifiers.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_operator_declarator.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_operator_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule operator-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule operator-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			operator_declaration.production_kind kind = (operator_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case operator_declaration.production_kind.g_operator_declaration_1:
					// traverse syntax tree node associated with production
					// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

						m_attributes_optional.Visit (visitor, appData);
						m_operator_modifiers.Visit (visitor, appData);
						m_operator_declarator.Visit (visitor, appData);
						m_operator_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_operator_modifiers?.reparent (this);
			m_operator_declarator?.reparent (this);
			m_operator_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule operator-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_operator_modifiers = null;
			m_operator_declarator = null;
			m_operator_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule operator-declaration

		// counter of all nodes associated with syntax rule operator-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule operator-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_operator_modifiers")] public operator_modifiers m_operator_modifiers { get; private set; }
		[DataMember (Name = "m_operator_declarator")] public operator_declarator m_operator_declarator { get; private set; }
		[DataMember (Name = "m_operator_body")] public operator_body m_operator_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule operator-declaration

		// delegate function (callback) prototype associated with syntax rule operator-declaration
		public delegate bool operator_declaration_Callback (SyntaxTreeCallbackReason reason, operator_declaration.production_kind kind, operator_declaration p_operator_declaration);

		// event associated with syntax rule operator-declaration
		public event operator_declaration_Callback operator_declaration_Event;

		// event trigger associated with syntax rule operator-declaration
		public bool Raise_operator_declaration_Event (SyntaxTreeCallbackReason reason, operator_declaration.production_kind kind, operator_declaration p_operator_declaration)
		{
			bool? status = operator_declaration_Event?.Invoke (reason, kind, p_operator_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule operator-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule operator-declaration
		//

		public void Traverse (operator_declaration p_operator_declaration)
		{
			if (p_operator_declaration.isLocked())
				return;
			p_operator_declaration.dolock();
			operator_declaration.production_kind kind = (operator_declaration.production_kind) p_operator_declaration.kind;
			p_operator_declaration.turn_reset ();
			if (Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_operator_declaration))
			switch (kind)
			{
				case operator_declaration.production_kind.g_operator_declaration_1:
					// traverse syntax tree node associated with production
					// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

					if (Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declaration))
						Traverse (p_operator_declaration.m_attributes_optional);
					p_operator_declaration.turn_inc ();
					if (Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declaration))
						Traverse (p_operator_declaration.m_operator_modifiers);
					p_operator_declaration.turn_inc ();
					if (Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declaration))
						Traverse (p_operator_declaration.m_operator_declarator);
					p_operator_declaration.turn_inc ();
					if (Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declaration))
						Traverse (p_operator_declaration.m_operator_body);
					p_operator_declaration.turn_inc ();
					Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_declaration);
				break;
			}
			Raise_operator_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_operator_declaration);
			p_operator_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule operator-declaration
		//

		public void TraverseCommon (operator_declaration p_operator_declaration)
		{
			operator_declaration.production_kind kind = (operator_declaration.production_kind) p_operator_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_operator_declaration))
			switch (kind)
			{
				case operator_declaration.production_kind.g_operator_declaration_1:
					// traverse syntax tree node associated with production
					// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

						TraverseCommon (p_operator_declaration.m_attributes_optional);
						TraverseCommon (p_operator_declaration.m_operator_modifiers);
						TraverseCommon (p_operator_declaration.m_operator_declarator);
						TraverseCommon (p_operator_declaration.m_operator_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_operator_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule operator-declaration

		//
		// create syntax tree node associated with production
		// operator-declaration: attributes-optional operator-modifiers operator-declarator operator-body

		//

		public operator_declaration operator_declaration_1 (attributes_optional p_attributes_optional, operator_modifiers p_operator_modifiers, operator_declarator p_operator_declarator, operator_body p_operator_body)
		{
			operator_declaration p_operator_declaration_ref = new operator_declaration(p_attributes_optional, p_operator_modifiers, p_operator_declarator, p_operator_body);
			p_attributes_optional.parent = p_operator_declaration_ref;
			p_operator_modifiers.parent = p_operator_declaration_ref;
			p_operator_declarator.parent = p_operator_declaration_ref;
			p_operator_body.parent = p_operator_declaration_ref;
			Raise_operator_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_declaration.production_kind.g_operator_declaration_1, p_operator_declaration_ref);
			return p_operator_declaration_ref;
		}
		#endregion
	};
}
