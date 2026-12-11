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
	// class associated with syntax rule namespace-member-declaration
	//

	[DataContract]
	public class	namespace_member_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-member-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-member-declaration
		{
			g_namespace_member_declaration_1 = 1,	// namespace-declaration

			g_namespace_member_declaration_2 = 2,	// type-declaration

		};
		#endregion
		#region production markers associated with the syntax rule namespace-member-declaration

		// markers associated with production: namespace-member-declaration -> namespace-declaration

		public enum production_marker_1 : ushort
		{
			m_namespace_declaration,
			final
		};

		// markers associated with production: namespace-member-declaration -> type-declaration

		public enum production_marker_2 : ushort
		{
			m_type_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-member-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-member-declaration

		//
		// Constructor associated with the following production(s)
		// namespace-member-declaration -> namespace-declaration

		//

		public namespace_member_declaration (namespace_declaration p_namespace_declaration) : base ((uint) ProductionID._namespace_member_declaration_ID, (uint) production_kind.g_namespace_member_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_namespace_declaration = p_namespace_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// namespace-member-declaration -> type-declaration

		//

		public namespace_member_declaration (type_declaration p_type_declaration) : base ((uint) ProductionID._namespace_member_declaration_ID, (uint) production_kind.g_namespace_member_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_declaration = p_type_declaration;
		}

		public namespace_member_declaration () { }

		// Copy constructor

		public namespace_member_declaration (namespace_member_declaration p_namespace_member_declaration) : base (p_namespace_member_declaration.id, p_namespace_member_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_member_declaration.appInfo;
			switch ((production_kind) p_namespace_member_declaration.kind)
			{
				case production_kind.g_namespace_member_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_namespace_declaration = (p_namespace_member_declaration.m_namespace_declaration != null) ? new namespace_declaration (p_namespace_member_declaration.m_namespace_declaration) : null) != null) m_namespace_declaration.parent = this;
					break;
				case production_kind.g_namespace_member_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_declaration = (p_namespace_member_declaration.m_type_declaration != null) ? new type_declaration (p_namespace_member_declaration.m_type_declaration) : null) != null) m_type_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_member_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_member_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_namespace_declaration?.Dispose ();
			m_type_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-member-declaration

		// Content changing function(s) associated with production(s) of syntax rule namespace-member-declaration

		//
		// Content changing function associated with following production(s)
		// namespace-member-declaration -> namespace-declaration

		//

		public void change(namespace_declaration p_namespace_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_member_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_namespace_declaration = p_namespace_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// namespace-member-declaration -> type-declaration

		//

		public void change(type_declaration p_type_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_member_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_declaration = p_type_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-member-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_namespace_declaration != null) && m_namespace_declaration.checkInclusion (element) ||
				(m_type_declaration != null) && m_type_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-member-declaration

		//
		// emit production tree node associated with any production of syntax rule namespace-member-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_namespace_member_declaration_1:
					// emit syntax tree node associated with production
					// namespace-member-declaration: namespace-declaration

					s += m_namespace_declaration.Emit (depth - 1);
				break;
				case production_kind.g_namespace_member_declaration_2:
					// emit syntax tree node associated with production
					// namespace-member-declaration: type-declaration

					s += m_type_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-member-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "namespace_member_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_namespace_member_declaration_1:
					// emit syntax tree node associated with production
					// namespace-member-declaration: namespace-declaration

					s += m_namespace_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_namespace_member_declaration_2:
					// emit syntax tree node associated with production
					// namespace-member-declaration: type-declaration

					s += m_type_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-member-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			namespace_member_declaration.production_kind kind = (namespace_member_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: namespace-declaration

						m_namespace_declaration.Visit (visitor, appData);
				break;
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_2:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: type-declaration

						m_type_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_namespace_declaration?.reparent (this);
			m_type_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule namespace-member-declaration
		//

		public void _init ()
		{
			m_namespace_declaration = null;
			m_type_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-member-declaration

		// counter of all nodes associated with syntax rule namespace-member-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-member-declaration
		[DataMember (Name = "m_namespace_declaration")] public namespace_declaration m_namespace_declaration { get; private set; }
		[DataMember (Name = "m_type_declaration")] public type_declaration m_type_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-member-declaration

		// delegate function (callback) prototype associated with syntax rule namespace-member-declaration
		public delegate bool namespace_member_declaration_Callback (SyntaxTreeCallbackReason reason, namespace_member_declaration.production_kind kind, namespace_member_declaration p_namespace_member_declaration);

		// event associated with syntax rule namespace-member-declaration
		public event namespace_member_declaration_Callback namespace_member_declaration_Event;

		// event trigger associated with syntax rule namespace-member-declaration
		public bool Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason reason, namespace_member_declaration.production_kind kind, namespace_member_declaration p_namespace_member_declaration)
		{
			bool? status = namespace_member_declaration_Event?.Invoke (reason, kind, p_namespace_member_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-member-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declaration
		//

		public void Traverse (namespace_member_declaration p_namespace_member_declaration)
		{
			if (p_namespace_member_declaration.isLocked())
				return;
			p_namespace_member_declaration.dolock();
			namespace_member_declaration.production_kind kind = (namespace_member_declaration.production_kind) p_namespace_member_declaration.kind;
			p_namespace_member_declaration.turn_reset ();
			if (Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_namespace_member_declaration))
			switch (kind)
			{
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: namespace-declaration

					if (Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_member_declaration))
						Traverse (p_namespace_member_declaration.m_namespace_declaration);
					p_namespace_member_declaration.turn_inc ();
					Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_member_declaration);
				break;
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_2:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: type-declaration

					if (Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_member_declaration))
						Traverse (p_namespace_member_declaration.m_type_declaration);
					p_namespace_member_declaration.turn_inc ();
					Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_namespace_member_declaration);
				break;
			}
			Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_namespace_member_declaration);
			p_namespace_member_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declaration
		//

		public void TraverseCommon (namespace_member_declaration p_namespace_member_declaration)
		{
			namespace_member_declaration.production_kind kind = (namespace_member_declaration.production_kind) p_namespace_member_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_namespace_member_declaration))
			switch (kind)
			{
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_1:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: namespace-declaration

						TraverseCommon (p_namespace_member_declaration.m_namespace_declaration);
				break;
				case namespace_member_declaration.production_kind.g_namespace_member_declaration_2:
					// traverse syntax tree node associated with production
					// namespace-member-declaration: type-declaration

						TraverseCommon (p_namespace_member_declaration.m_type_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_namespace_member_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-member-declaration

		//
		// create syntax tree node associated with production
		// namespace-member-declaration: namespace-declaration

		//

		public namespace_member_declaration namespace_member_declaration_1 (namespace_declaration p_namespace_declaration)
		{
			namespace_member_declaration p_namespace_member_declaration_ref = new namespace_member_declaration(p_namespace_declaration);
			p_namespace_declaration.parent = p_namespace_member_declaration_ref;
			Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_member_declaration.production_kind.g_namespace_member_declaration_1, p_namespace_member_declaration_ref);
			return p_namespace_member_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// namespace-member-declaration: type-declaration

		//

		public namespace_member_declaration namespace_member_declaration_2 (type_declaration p_type_declaration)
		{
			namespace_member_declaration p_namespace_member_declaration_ref = new namespace_member_declaration(p_type_declaration);
			p_type_declaration.parent = p_namespace_member_declaration_ref;
			Raise_namespace_member_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_member_declaration.production_kind.g_namespace_member_declaration_2, p_namespace_member_declaration_ref);
			return p_namespace_member_declaration_ref;
		}
		#endregion
	};
}
