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
	// class associated with syntax rule indexer-modifiers
	//

	[DataContract]
	public class	indexer_modifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule indexer-modifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule indexer-modifiers
		{
			g_indexer_modifiers_1 = 1,	// indexer-modifier

			g_indexer_modifiers_2 = 2,	// indexer-modifiers indexer-modifier

		};
		#endregion
		#region production markers associated with the syntax rule indexer-modifiers

		// markers associated with production: indexer-modifiers -> indexer-modifier

		public enum production_marker_1 : ushort
		{
			m_indexer_modifier,
			final
		};

		// markers associated with production: indexer-modifiers -> indexer-modifiers indexer-modifier

		public enum production_marker_2 : ushort
		{
			m_indexer_modifiers,
			m_indexer_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule indexer-modifiers

		// Constructor declaration(s) associated with production(s) of syntax rule indexer-modifiers

		//
		// Constructor associated with the following production(s)
		// indexer-modifiers -> indexer-modifier

		//

		public indexer_modifiers (indexer_modifier p_indexer_modifier) : base ((uint) ProductionID._indexer_modifiers_ID, (uint) production_kind.g_indexer_modifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_indexer_modifier = p_indexer_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// indexer-modifiers -> indexer-modifiers indexer-modifier

		//

		public indexer_modifiers (indexer_modifiers p_indexer_modifiers, indexer_modifier p_indexer_modifier) : base ((uint) ProductionID._indexer_modifiers_ID, (uint) production_kind.g_indexer_modifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_indexer_modifiers = p_indexer_modifiers;
			children[1] = m_indexer_modifier = p_indexer_modifier;
		}

		public indexer_modifiers () { }

		// Copy constructor

		public indexer_modifiers (indexer_modifiers p_indexer_modifiers) : base (p_indexer_modifiers.id, p_indexer_modifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_indexer_modifiers.appInfo;
			switch ((production_kind) p_indexer_modifiers.kind)
			{
				case production_kind.g_indexer_modifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_indexer_modifier = (p_indexer_modifiers.m_indexer_modifier != null) ? new indexer_modifier (p_indexer_modifiers.m_indexer_modifier) : null) != null) m_indexer_modifier.parent = this;
					break;
				case production_kind.g_indexer_modifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_indexer_modifiers = (p_indexer_modifiers.m_indexer_modifiers != null) ? new indexer_modifiers (p_indexer_modifiers.m_indexer_modifiers) : null) != null) m_indexer_modifiers.parent = this;
					if ((children [1] = m_indexer_modifier = (p_indexer_modifiers.m_indexer_modifier != null) ? new indexer_modifier (p_indexer_modifiers.m_indexer_modifier) : null) != null) m_indexer_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "indexer_modifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new indexer_modifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_indexer_modifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule indexer-modifiers

		// Content changing function(s) associated with production(s) of syntax rule indexer-modifiers

		//
		// Content changing function associated with following production(s)
		// indexer-modifiers -> indexer-modifier

		//

		public void change(indexer_modifier p_indexer_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_modifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_indexer_modifier = p_indexer_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// indexer-modifiers -> indexer-modifiers indexer-modifier

		//

		public void change(indexer_modifiers p_indexer_modifiers, indexer_modifier p_indexer_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_modifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_indexer_modifiers = p_indexer_modifiers;
			children [1] = m_indexer_modifier = p_indexer_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule indexer-modifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_indexer_modifier != null) && node.m_indexer_modifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule indexer-modifiers

		//
		// emit production tree node associated with any production of syntax rule indexer-modifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_indexer_modifiers_1:
						// emit syntax tree node associated with production
						// indexer-modifiers: indexer-modifier

						s += " " + node.m_indexer_modifier.Emit (depth - 1);
						break;
					case production_kind.g_indexer_modifiers_2:
						// emit syntax tree node associated with production
						// indexer-modifiers: indexer-modifiers indexer-modifier

						s += " " + node.m_indexer_modifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule indexer-modifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "indexer_modifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_indexer_modifiers_1:
						// emit syntax tree node associated with production
						// indexer-modifiers: indexer-modifier

						str += node.m_indexer_modifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_indexer_modifiers_2:
						// emit syntax tree node associated with production
						// indexer-modifiers: indexer-modifiers indexer-modifier

						str += ' ';
						str += node.m_indexer_modifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule indexer-modifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					indexer_modifiers.production_kind kind = (indexer_modifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case indexer_modifiers.production_kind.g_indexer_modifiers_1:
							// traverse syntax tree node associated with production
							// indexer-modifiers: indexer-modifier

							node.m_indexer_modifier.Visit (visitor, appData);
							break;
						case indexer_modifiers.production_kind.g_indexer_modifiers_2:
							// traverse syntax tree node associated with production
							// indexer-modifiers: indexer-modifiers indexer-modifier

							node.m_indexer_modifier.Visit (visitor, appData);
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
			for (indexer_modifiers node = this; node != null; node = node.m_indexer_modifiers)
			{
				node.parent = parent;
				node.m_indexer_modifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule indexer-modifiers
		//

		public void _init ()
		{
			m_indexer_modifier = null;
			m_indexer_modifiers = null;
		}

		public delegate object IteratorDelegate (indexer_modifiers p_indexer_modifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<indexer_modifiers> stack = new Stack<indexer_modifiers> ();
			indexer_modifiers p_indexer_modifiers;
			for (p_indexer_modifiers = this; p_indexer_modifiers != null; p_indexer_modifiers = p_indexer_modifiers.m_indexer_modifiers)
				stack.Push (p_indexer_modifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule indexer-modifiers

		// counter of all nodes associated with syntax rule indexer-modifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule indexer-modifiers
		[DataMember (Name = "m_indexer_modifier")] public indexer_modifier m_indexer_modifier { get; private set; }
		[DataMember (Name = "m_indexer_modifiers")] public indexer_modifiers m_indexer_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule indexer-modifiers

		// delegate function (callback) prototype associated with syntax rule indexer-modifiers
		public delegate bool indexer_modifiers_Callback (SyntaxTreeCallbackReason reason, indexer_modifiers.production_kind kind, indexer_modifiers p_indexer_modifiers);

		// event associated with syntax rule indexer-modifiers
		public event indexer_modifiers_Callback indexer_modifiers_Event;

		// event trigger associated with syntax rule indexer-modifiers
		public bool Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason reason, indexer_modifiers.production_kind kind, indexer_modifiers p_indexer_modifiers)
		{
			bool? status = indexer_modifiers_Event?.Invoke (reason, kind, p_indexer_modifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule indexer-modifiers
		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers
		//

		public void Traverse (indexer_modifiers p_indexer_modifiers)
		{
			if (p_indexer_modifiers.isLocked())
				return;
			if (Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (indexer_modifiers.production_kind) p_indexer_modifiers.kind, p_indexer_modifiers))
				p_indexer_modifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					indexer_modifiers.production_kind kind = (indexer_modifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case indexer_modifiers.production_kind.g_indexer_modifiers_1:
								// traverse syntax tree node associated with production
								// indexer-modifiers: indexer-modifier

								if (Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_indexer_modifier);
								node.turn_inc ();
								Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case indexer_modifiers.production_kind.g_indexer_modifiers_2:
								// traverse syntax tree node associated with production
								// indexer-modifiers: indexer-modifiers indexer-modifier

								if (Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_indexer_modifier);
								node.turn_inc ();
								Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (indexer_modifiers.production_kind) p_indexer_modifiers.kind, p_indexer_modifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers
		//

		public void TraverseCommon (indexer_modifiers p_indexer_modifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_indexer_modifiers.kind, p_indexer_modifiers))
				p_indexer_modifiers.Iterate (null, (node, appData) =>
				{
					indexer_modifiers.production_kind kind = (indexer_modifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case indexer_modifiers.production_kind.g_indexer_modifiers_1:
							// traverse syntax tree node associated with production
							// indexer-modifiers: indexer-modifier

							TraverseCommon (node.m_indexer_modifier);
							break;
						case indexer_modifiers.production_kind.g_indexer_modifiers_2:
							// traverse syntax tree node associated with production
							// indexer-modifiers: indexer-modifiers indexer-modifier

							TraverseCommon (node.m_indexer_modifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_indexer_modifiers.kind, p_indexer_modifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule indexer-modifiers

		//
		// create syntax tree node associated with production
		// indexer-modifiers: indexer-modifier

		//

		public indexer_modifiers indexer_modifiers_1 (indexer_modifier p_indexer_modifier)
		{
			indexer_modifiers p_indexer_modifiers_ref = new indexer_modifiers(p_indexer_modifier);
			p_indexer_modifier.parent = p_indexer_modifiers_ref;
			Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_modifiers.production_kind.g_indexer_modifiers_1, p_indexer_modifiers_ref);
			return p_indexer_modifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// indexer-modifiers: indexer-modifiers indexer-modifier

		//

		public indexer_modifiers indexer_modifiers_2 (indexer_modifiers p_indexer_modifiers, indexer_modifier p_indexer_modifier)
		{
			indexer_modifiers p_indexer_modifiers_ref = new indexer_modifiers(p_indexer_modifiers, p_indexer_modifier);
			p_indexer_modifiers.parent = p_indexer_modifiers_ref;
			p_indexer_modifier.parent = p_indexer_modifiers_ref;
			Raise_indexer_modifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_modifiers.production_kind.g_indexer_modifiers_2, p_indexer_modifiers_ref);
			return p_indexer_modifiers_ref;
		}
		#endregion
	};
}
