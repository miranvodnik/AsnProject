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
	// class associated with syntax rule namespace-member-declarations
	//

	[DataContract]
	public class	namespace_member_declarations : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule namespace-member-declarations
		public enum production_kind : ushort	// enumerated production(s) of syntax rule namespace-member-declarations
		{
			g_namespace_member_declarations_1 = 1,	// namespace-member-declaration

			g_namespace_member_declarations_2 = 2,	// namespace-member-declarations namespace-member-declaration

		};
		#endregion
		#region production markers associated with the syntax rule namespace-member-declarations

		// markers associated with production: namespace-member-declarations -> namespace-member-declaration

		public enum production_marker_1 : ushort
		{
			m_namespace_member_declaration,
			final
		};

		// markers associated with production: namespace-member-declarations -> namespace-member-declarations namespace-member-declaration

		public enum production_marker_2 : ushort
		{
			m_namespace_member_declarations,
			m_namespace_member_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule namespace-member-declarations

		// Constructor declaration(s) associated with production(s) of syntax rule namespace-member-declarations

		//
		// Constructor associated with the following production(s)
		// namespace-member-declarations -> namespace-member-declaration

		//

		public namespace_member_declarations (namespace_member_declaration p_namespace_member_declaration) : base ((uint) ProductionID._namespace_member_declarations_ID, (uint) production_kind.g_namespace_member_declarations_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_namespace_member_declaration = p_namespace_member_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// namespace-member-declarations -> namespace-member-declarations namespace-member-declaration

		//

		public namespace_member_declarations (namespace_member_declarations p_namespace_member_declarations, namespace_member_declaration p_namespace_member_declaration) : base ((uint) ProductionID._namespace_member_declarations_ID, (uint) production_kind.g_namespace_member_declarations_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_namespace_member_declarations = p_namespace_member_declarations;
			children[1] = m_namespace_member_declaration = p_namespace_member_declaration;
		}

		public namespace_member_declarations () { }

		// Copy constructor

		public namespace_member_declarations (namespace_member_declarations p_namespace_member_declarations) : base (p_namespace_member_declarations.id, p_namespace_member_declarations.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_namespace_member_declarations.appInfo;
			switch ((production_kind) p_namespace_member_declarations.kind)
			{
				case production_kind.g_namespace_member_declarations_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_namespace_member_declaration = (p_namespace_member_declarations.m_namespace_member_declaration != null) ? new namespace_member_declaration (p_namespace_member_declarations.m_namespace_member_declaration) : null) != null) m_namespace_member_declaration.parent = this;
					break;
				case production_kind.g_namespace_member_declarations_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_namespace_member_declarations = (p_namespace_member_declarations.m_namespace_member_declarations != null) ? new namespace_member_declarations (p_namespace_member_declarations.m_namespace_member_declarations) : null) != null) m_namespace_member_declarations.parent = this;
					if ((children [1] = m_namespace_member_declaration = (p_namespace_member_declarations.m_namespace_member_declaration != null) ? new namespace_member_declaration (p_namespace_member_declarations.m_namespace_member_declaration) : null) != null) m_namespace_member_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "namespace_member_declarations" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new namespace_member_declarations (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_namespace_member_declaration?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule namespace-member-declarations

		// Content changing function(s) associated with production(s) of syntax rule namespace-member-declarations

		//
		// Content changing function associated with following production(s)
		// namespace-member-declarations -> namespace-member-declaration

		//

		public void change(namespace_member_declaration p_namespace_member_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_member_declarations_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_namespace_member_declaration = p_namespace_member_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// namespace-member-declarations -> namespace-member-declarations namespace-member-declaration

		//

		public void change(namespace_member_declarations p_namespace_member_declarations, namespace_member_declaration p_namespace_member_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_namespace_member_declarations_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_namespace_member_declarations = p_namespace_member_declarations;
			children [1] = m_namespace_member_declaration = p_namespace_member_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule namespace-member-declarations
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_namespace_member_declaration != null) && node.m_namespace_member_declaration.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule namespace-member-declarations

		//
		// emit production tree node associated with any production of syntax rule namespace-member-declarations
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_namespace_member_declarations_1:
						// emit syntax tree node associated with production
						// namespace-member-declarations: namespace-member-declaration

						s += " " + node.m_namespace_member_declaration.Emit (depth - 1);
						break;
					case production_kind.g_namespace_member_declarations_2:
						// emit syntax tree node associated with production
						// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

						s += " " + node.m_namespace_member_declaration.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule namespace-member-declarations
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "namespace_member_declarations (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_namespace_member_declarations_1:
						// emit syntax tree node associated with production
						// namespace-member-declarations: namespace-member-declaration

						str += node.m_namespace_member_declaration.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_namespace_member_declarations_2:
						// emit syntax tree node associated with production
						// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

						str += ' ';
						str += node.m_namespace_member_declaration.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule namespace-member-declarations

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declarations with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					namespace_member_declarations.production_kind kind = (namespace_member_declarations.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case namespace_member_declarations.production_kind.g_namespace_member_declarations_1:
							// traverse syntax tree node associated with production
							// namespace-member-declarations: namespace-member-declaration

							node.m_namespace_member_declaration.Visit (visitor, appData);
							break;
						case namespace_member_declarations.production_kind.g_namespace_member_declarations_2:
							// traverse syntax tree node associated with production
							// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

							node.m_namespace_member_declaration.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (namespace_member_declarations node = this; node != null; node = node.m_namespace_member_declarations)
			{
				node.parent = parent;
				node.m_namespace_member_declaration?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule namespace-member-declarations
		//

		public void _init ()
		{
			m_namespace_member_declaration = null;
			m_namespace_member_declarations = null;
		}

		public delegate object IteratorDelegate (namespace_member_declarations p_namespace_member_declarations, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<namespace_member_declarations> stack = new Stack<namespace_member_declarations> ();
			namespace_member_declarations p_namespace_member_declarations;
			for (p_namespace_member_declarations = this; p_namespace_member_declarations != null; p_namespace_member_declarations = p_namespace_member_declarations.m_namespace_member_declarations)
				stack.Push (p_namespace_member_declarations);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule namespace-member-declarations

		// counter of all nodes associated with syntax rule namespace-member-declarations
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule namespace-member-declarations
		[DataMember (Name = "m_namespace_member_declaration")] public namespace_member_declaration m_namespace_member_declaration { get; private set; }
		[DataMember (Name = "m_namespace_member_declarations")] public namespace_member_declarations m_namespace_member_declarations { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule namespace-member-declarations

		// delegate function (callback) prototype associated with syntax rule namespace-member-declarations
		public delegate bool namespace_member_declarations_Callback (SyntaxTreeCallbackReason reason, namespace_member_declarations.production_kind kind, namespace_member_declarations p_namespace_member_declarations);

		// event associated with syntax rule namespace-member-declarations
		public event namespace_member_declarations_Callback namespace_member_declarations_Event;

		// event trigger associated with syntax rule namespace-member-declarations
		public bool Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason reason, namespace_member_declarations.production_kind kind, namespace_member_declarations p_namespace_member_declarations)
		{
			bool? status = namespace_member_declarations_Event?.Invoke (reason, kind, p_namespace_member_declarations);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule namespace-member-declarations
		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declarations
		//

		public void Traverse (namespace_member_declarations p_namespace_member_declarations)
		{
			if (p_namespace_member_declarations.isLocked())
				return;
			if (Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (namespace_member_declarations.production_kind) p_namespace_member_declarations.kind, p_namespace_member_declarations))
				p_namespace_member_declarations.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					namespace_member_declarations.production_kind kind = (namespace_member_declarations.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case namespace_member_declarations.production_kind.g_namespace_member_declarations_1:
								// traverse syntax tree node associated with production
								// namespace-member-declarations: namespace-member-declaration

								if (Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_namespace_member_declaration);
								node.turn_inc ();
								Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case namespace_member_declarations.production_kind.g_namespace_member_declarations_2:
								// traverse syntax tree node associated with production
								// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

								if (Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_namespace_member_declaration);
								node.turn_inc ();
								Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (namespace_member_declarations.production_kind) p_namespace_member_declarations.kind, p_namespace_member_declarations);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule namespace-member-declarations
		//

		public void TraverseCommon (namespace_member_declarations p_namespace_member_declarations)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_namespace_member_declarations.kind, p_namespace_member_declarations))
				p_namespace_member_declarations.Iterate (null, (node, appData) =>
				{
					namespace_member_declarations.production_kind kind = (namespace_member_declarations.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case namespace_member_declarations.production_kind.g_namespace_member_declarations_1:
							// traverse syntax tree node associated with production
							// namespace-member-declarations: namespace-member-declaration

							TraverseCommon (node.m_namespace_member_declaration);
							break;
						case namespace_member_declarations.production_kind.g_namespace_member_declarations_2:
							// traverse syntax tree node associated with production
							// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

							TraverseCommon (node.m_namespace_member_declaration);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_namespace_member_declarations.kind, p_namespace_member_declarations);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule namespace-member-declarations

		//
		// create syntax tree node associated with production
		// namespace-member-declarations: namespace-member-declaration

		//

		public namespace_member_declarations namespace_member_declarations_1 (namespace_member_declaration p_namespace_member_declaration)
		{
			namespace_member_declarations p_namespace_member_declarations_ref = new namespace_member_declarations(p_namespace_member_declaration);
			p_namespace_member_declaration.parent = p_namespace_member_declarations_ref;
			Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_member_declarations.production_kind.g_namespace_member_declarations_1, p_namespace_member_declarations_ref);
			return p_namespace_member_declarations_ref;
		}

		//
		// create syntax tree node associated with production
		// namespace-member-declarations: namespace-member-declarations namespace-member-declaration

		//

		public namespace_member_declarations namespace_member_declarations_2 (namespace_member_declarations p_namespace_member_declarations, namespace_member_declaration p_namespace_member_declaration)
		{
			namespace_member_declarations p_namespace_member_declarations_ref = new namespace_member_declarations(p_namespace_member_declarations, p_namespace_member_declaration);
			p_namespace_member_declarations.parent = p_namespace_member_declarations_ref;
			p_namespace_member_declaration.parent = p_namespace_member_declarations_ref;
			Raise_namespace_member_declarations_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, namespace_member_declarations.production_kind.g_namespace_member_declarations_2, p_namespace_member_declarations_ref);
			return p_namespace_member_declarations_ref;
		}
		#endregion
	};
}
