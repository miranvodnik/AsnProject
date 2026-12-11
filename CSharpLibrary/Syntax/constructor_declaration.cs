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
	// class associated with syntax rule constructor-declaration
	//

	[DataContract]
	public class	constructor_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-declaration
		{
			g_constructor_declaration_1 = 1,	// attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

		};
		#endregion
		#region production markers associated with the syntax rule constructor-declaration

		// markers associated with production: constructor-declaration -> attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_constructor_modifiers_optional,
			m_constructor_declarator,
			m_constructor_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-declaration

		//
		// Constructor associated with the following production(s)
		// constructor-declaration -> attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

		//

		public constructor_declaration (attributes_optional p_attributes_optional, constructor_modifiers_optional p_constructor_modifiers_optional, constructor_declarator p_constructor_declarator, constructor_body p_constructor_body) : base ((uint) ProductionID._constructor_declaration_ID, (uint) production_kind.g_constructor_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_constructor_modifiers_optional = p_constructor_modifiers_optional;
			children[2] = m_constructor_declarator = p_constructor_declarator;
			children[3] = m_constructor_body = p_constructor_body;
		}

		public constructor_declaration () { }

		// Copy constructor

		public constructor_declaration (constructor_declaration p_constructor_declaration) : base (p_constructor_declaration.id, p_constructor_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_declaration.appInfo;
			switch ((production_kind) p_constructor_declaration.kind)
			{
				case production_kind.g_constructor_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_constructor_declaration.m_attributes_optional != null) ? new attributes_optional (p_constructor_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_constructor_modifiers_optional = (p_constructor_declaration.m_constructor_modifiers_optional != null) ? new constructor_modifiers_optional (p_constructor_declaration.m_constructor_modifiers_optional) : null) != null) m_constructor_modifiers_optional.parent = this;
					if ((children [2] = m_constructor_declarator = (p_constructor_declaration.m_constructor_declarator != null) ? new constructor_declarator (p_constructor_declaration.m_constructor_declarator) : null) != null) m_constructor_declarator.parent = this;
					if ((children [3] = m_constructor_body = (p_constructor_declaration.m_constructor_body != null) ? new constructor_body (p_constructor_declaration.m_constructor_body) : null) != null) m_constructor_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_constructor_modifiers_optional?.Dispose ();
			m_constructor_declarator?.Dispose ();
			m_constructor_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-declaration

		// Content changing function(s) associated with production(s) of syntax rule constructor-declaration

		//
		// Content changing function associated with following production(s)
		// constructor-declaration -> attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

		//

		public void change(attributes_optional p_attributes_optional, constructor_modifiers_optional p_constructor_modifiers_optional, constructor_declarator p_constructor_declarator, constructor_body p_constructor_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_constructor_modifiers_optional = p_constructor_modifiers_optional;
			children [2] = m_constructor_declarator = p_constructor_declarator;
			children [3] = m_constructor_body = p_constructor_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_constructor_modifiers_optional != null) && m_constructor_modifiers_optional.checkInclusion (element) ||
				(m_constructor_declarator != null) && m_constructor_declarator.checkInclusion (element) ||
				(m_constructor_body != null) && m_constructor_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-declaration

		//
		// emit production tree node associated with any production of syntax rule constructor-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_declaration_1:
					// emit syntax tree node associated with production
					// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_constructor_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_constructor_declarator.Emit (depth - 1);
					s += " ";
					s += m_constructor_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_declaration_1:
					// emit syntax tree node associated with production
					// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constructor_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constructor_declarator.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_constructor_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_declaration.production_kind kind = (constructor_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_declaration.production_kind.g_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

						m_attributes_optional.Visit (visitor, appData);
						m_constructor_modifiers_optional.Visit (visitor, appData);
						m_constructor_declarator.Visit (visitor, appData);
						m_constructor_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_constructor_modifiers_optional?.reparent (this);
			m_constructor_declarator?.reparent (this);
			m_constructor_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_constructor_modifiers_optional = null;
			m_constructor_declarator = null;
			m_constructor_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-declaration

		// counter of all nodes associated with syntax rule constructor-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_constructor_modifiers_optional")] public constructor_modifiers_optional m_constructor_modifiers_optional { get; private set; }
		[DataMember (Name = "m_constructor_declarator")] public constructor_declarator m_constructor_declarator { get; private set; }
		[DataMember (Name = "m_constructor_body")] public constructor_body m_constructor_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-declaration

		// delegate function (callback) prototype associated with syntax rule constructor-declaration
		public delegate bool constructor_declaration_Callback (SyntaxTreeCallbackReason reason, constructor_declaration.production_kind kind, constructor_declaration p_constructor_declaration);

		// event associated with syntax rule constructor-declaration
		public event constructor_declaration_Callback constructor_declaration_Event;

		// event trigger associated with syntax rule constructor-declaration
		public bool Raise_constructor_declaration_Event (SyntaxTreeCallbackReason reason, constructor_declaration.production_kind kind, constructor_declaration p_constructor_declaration)
		{
			bool? status = constructor_declaration_Event?.Invoke (reason, kind, p_constructor_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declaration
		//

		public void Traverse (constructor_declaration p_constructor_declaration)
		{
			if (p_constructor_declaration.isLocked())
				return;
			p_constructor_declaration.dolock();
			constructor_declaration.production_kind kind = (constructor_declaration.production_kind) p_constructor_declaration.kind;
			p_constructor_declaration.turn_reset ();
			if (Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_declaration))
			switch (kind)
			{
				case constructor_declaration.production_kind.g_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

					if (Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declaration))
						Traverse (p_constructor_declaration.m_attributes_optional);
					p_constructor_declaration.turn_inc ();
					if (Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declaration))
						Traverse (p_constructor_declaration.m_constructor_modifiers_optional);
					p_constructor_declaration.turn_inc ();
					if (Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declaration))
						Traverse (p_constructor_declaration.m_constructor_declarator);
					p_constructor_declaration.turn_inc ();
					if (Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declaration))
						Traverse (p_constructor_declaration.m_constructor_body);
					p_constructor_declaration.turn_inc ();
					Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declaration);
				break;
			}
			Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_declaration);
			p_constructor_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declaration
		//

		public void TraverseCommon (constructor_declaration p_constructor_declaration)
		{
			constructor_declaration.production_kind kind = (constructor_declaration.production_kind) p_constructor_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_declaration))
			switch (kind)
			{
				case constructor_declaration.production_kind.g_constructor_declaration_1:
					// traverse syntax tree node associated with production
					// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

						TraverseCommon (p_constructor_declaration.m_attributes_optional);
						TraverseCommon (p_constructor_declaration.m_constructor_modifiers_optional);
						TraverseCommon (p_constructor_declaration.m_constructor_declarator);
						TraverseCommon (p_constructor_declaration.m_constructor_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-declaration

		//
		// create syntax tree node associated with production
		// constructor-declaration: attributes-optional constructor-modifiers-optional constructor-declarator constructor-body

		//

		public constructor_declaration constructor_declaration_1 (attributes_optional p_attributes_optional, constructor_modifiers_optional p_constructor_modifiers_optional, constructor_declarator p_constructor_declarator, constructor_body p_constructor_body)
		{
			constructor_declaration p_constructor_declaration_ref = new constructor_declaration(p_attributes_optional, p_constructor_modifiers_optional, p_constructor_declarator, p_constructor_body);
			p_attributes_optional.parent = p_constructor_declaration_ref;
			p_constructor_modifiers_optional.parent = p_constructor_declaration_ref;
			p_constructor_declarator.parent = p_constructor_declaration_ref;
			p_constructor_body.parent = p_constructor_declaration_ref;
			Raise_constructor_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_declaration.production_kind.g_constructor_declaration_1, p_constructor_declaration_ref);
			return p_constructor_declaration_ref;
		}
		#endregion
	};
}
