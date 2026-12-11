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
	// class associated with syntax rule indexer-declaration
	//

	[DataContract]
	public class	indexer_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule indexer-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule indexer-declaration
		{
			g_indexer_declaration_1 = 1,	// attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

		};
		#endregion
		#region production markers associated with the syntax rule indexer-declaration

		// markers associated with production: indexer-declaration -> attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_indexer_modifiers_optional,
			m_indexer_declarator,
			m_indexer_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule indexer-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule indexer-declaration

		//
		// Constructor associated with the following production(s)
		// indexer-declaration -> attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

		//

		public indexer_declaration (attributes_optional p_attributes_optional, indexer_modifiers_optional p_indexer_modifiers_optional, indexer_declarator p_indexer_declarator, indexer_body p_indexer_body) : base ((uint) ProductionID._indexer_declaration_ID, (uint) production_kind.g_indexer_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_indexer_modifiers_optional = p_indexer_modifiers_optional;
			children[2] = m_indexer_declarator = p_indexer_declarator;
			children[3] = m_indexer_body = p_indexer_body;
		}

		public indexer_declaration () { }

		// Copy constructor

		public indexer_declaration (indexer_declaration p_indexer_declaration) : base (p_indexer_declaration.id, p_indexer_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_indexer_declaration.appInfo;
			switch ((production_kind) p_indexer_declaration.kind)
			{
				case production_kind.g_indexer_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_attributes_optional = (p_indexer_declaration.m_attributes_optional != null) ? new attributes_optional (p_indexer_declaration.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_indexer_modifiers_optional = (p_indexer_declaration.m_indexer_modifiers_optional != null) ? new indexer_modifiers_optional (p_indexer_declaration.m_indexer_modifiers_optional) : null) != null) m_indexer_modifiers_optional.parent = this;
					if ((children [2] = m_indexer_declarator = (p_indexer_declaration.m_indexer_declarator != null) ? new indexer_declarator (p_indexer_declaration.m_indexer_declarator) : null) != null) m_indexer_declarator.parent = this;
					if ((children [3] = m_indexer_body = (p_indexer_declaration.m_indexer_body != null) ? new indexer_body (p_indexer_declaration.m_indexer_body) : null) != null) m_indexer_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "indexer_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new indexer_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_indexer_modifiers_optional?.Dispose ();
			m_indexer_declarator?.Dispose ();
			m_indexer_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule indexer-declaration

		// Content changing function(s) associated with production(s) of syntax rule indexer-declaration

		//
		// Content changing function associated with following production(s)
		// indexer-declaration -> attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

		//

		public void change(attributes_optional p_attributes_optional, indexer_modifiers_optional p_indexer_modifiers_optional, indexer_declarator p_indexer_declarator, indexer_body p_indexer_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_indexer_modifiers_optional = p_indexer_modifiers_optional;
			children [2] = m_indexer_declarator = p_indexer_declarator;
			children [3] = m_indexer_body = p_indexer_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule indexer-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_indexer_modifiers_optional != null) && m_indexer_modifiers_optional.checkInclusion (element) ||
				(m_indexer_declarator != null) && m_indexer_declarator.checkInclusion (element) ||
				(m_indexer_body != null) && m_indexer_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule indexer-declaration

		//
		// emit production tree node associated with any production of syntax rule indexer-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_indexer_declaration_1:
					// emit syntax tree node associated with production
					// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_indexer_modifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_indexer_declarator.Emit (depth - 1);
					s += " ";
					s += m_indexer_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule indexer-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "indexer_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_indexer_declaration_1:
					// emit syntax tree node associated with production
					// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_indexer_modifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_indexer_declarator.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_indexer_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule indexer-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			indexer_declaration.production_kind kind = (indexer_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case indexer_declaration.production_kind.g_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

						m_attributes_optional.Visit (visitor, appData);
						m_indexer_modifiers_optional.Visit (visitor, appData);
						m_indexer_declarator.Visit (visitor, appData);
						m_indexer_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_indexer_modifiers_optional?.reparent (this);
			m_indexer_declarator?.reparent (this);
			m_indexer_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule indexer-declaration
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_indexer_modifiers_optional = null;
			m_indexer_declarator = null;
			m_indexer_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule indexer-declaration

		// counter of all nodes associated with syntax rule indexer-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule indexer-declaration
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_indexer_modifiers_optional")] public indexer_modifiers_optional m_indexer_modifiers_optional { get; private set; }
		[DataMember (Name = "m_indexer_declarator")] public indexer_declarator m_indexer_declarator { get; private set; }
		[DataMember (Name = "m_indexer_body")] public indexer_body m_indexer_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule indexer-declaration

		// delegate function (callback) prototype associated with syntax rule indexer-declaration
		public delegate bool indexer_declaration_Callback (SyntaxTreeCallbackReason reason, indexer_declaration.production_kind kind, indexer_declaration p_indexer_declaration);

		// event associated with syntax rule indexer-declaration
		public event indexer_declaration_Callback indexer_declaration_Event;

		// event trigger associated with syntax rule indexer-declaration
		public bool Raise_indexer_declaration_Event (SyntaxTreeCallbackReason reason, indexer_declaration.production_kind kind, indexer_declaration p_indexer_declaration)
		{
			bool? status = indexer_declaration_Event?.Invoke (reason, kind, p_indexer_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule indexer-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declaration
		//

		public void Traverse (indexer_declaration p_indexer_declaration)
		{
			if (p_indexer_declaration.isLocked())
				return;
			p_indexer_declaration.dolock();
			indexer_declaration.production_kind kind = (indexer_declaration.production_kind) p_indexer_declaration.kind;
			p_indexer_declaration.turn_reset ();
			if (Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_indexer_declaration))
			switch (kind)
			{
				case indexer_declaration.production_kind.g_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

					if (Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declaration))
						Traverse (p_indexer_declaration.m_attributes_optional);
					p_indexer_declaration.turn_inc ();
					if (Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declaration))
						Traverse (p_indexer_declaration.m_indexer_modifiers_optional);
					p_indexer_declaration.turn_inc ();
					if (Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declaration))
						Traverse (p_indexer_declaration.m_indexer_declarator);
					p_indexer_declaration.turn_inc ();
					if (Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declaration))
						Traverse (p_indexer_declaration.m_indexer_body);
					p_indexer_declaration.turn_inc ();
					Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declaration);
				break;
			}
			Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_indexer_declaration);
			p_indexer_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declaration
		//

		public void TraverseCommon (indexer_declaration p_indexer_declaration)
		{
			indexer_declaration.production_kind kind = (indexer_declaration.production_kind) p_indexer_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_indexer_declaration))
			switch (kind)
			{
				case indexer_declaration.production_kind.g_indexer_declaration_1:
					// traverse syntax tree node associated with production
					// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

						TraverseCommon (p_indexer_declaration.m_attributes_optional);
						TraverseCommon (p_indexer_declaration.m_indexer_modifiers_optional);
						TraverseCommon (p_indexer_declaration.m_indexer_declarator);
						TraverseCommon (p_indexer_declaration.m_indexer_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_indexer_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule indexer-declaration

		//
		// create syntax tree node associated with production
		// indexer-declaration: attributes-optional indexer-modifiers-optional indexer-declarator indexer-body

		//

		public indexer_declaration indexer_declaration_1 (attributes_optional p_attributes_optional, indexer_modifiers_optional p_indexer_modifiers_optional, indexer_declarator p_indexer_declarator, indexer_body p_indexer_body)
		{
			indexer_declaration p_indexer_declaration_ref = new indexer_declaration(p_attributes_optional, p_indexer_modifiers_optional, p_indexer_declarator, p_indexer_body);
			p_attributes_optional.parent = p_indexer_declaration_ref;
			p_indexer_modifiers_optional.parent = p_indexer_declaration_ref;
			p_indexer_declarator.parent = p_indexer_declaration_ref;
			p_indexer_body.parent = p_indexer_declaration_ref;
			Raise_indexer_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_declaration.production_kind.g_indexer_declaration_1, p_indexer_declaration_ref);
			return p_indexer_declaration_ref;
		}
		#endregion
	};
}
