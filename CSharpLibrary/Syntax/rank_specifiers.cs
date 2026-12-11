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
	// class associated with syntax rule rank-specifiers
	//

	[DataContract]
	public class	rank_specifiers : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule rank-specifiers
		public enum production_kind : ushort	// enumerated production(s) of syntax rule rank-specifiers
		{
			g_rank_specifiers_1 = 1,	// rank-specifier

			g_rank_specifiers_2 = 2,	// rank-specifiers rank-specifier

		};
		#endregion
		#region production markers associated with the syntax rule rank-specifiers

		// markers associated with production: rank-specifiers -> rank-specifier

		public enum production_marker_1 : ushort
		{
			m_rank_specifier,
			final
		};

		// markers associated with production: rank-specifiers -> rank-specifiers rank-specifier

		public enum production_marker_2 : ushort
		{
			m_rank_specifiers,
			m_rank_specifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule rank-specifiers

		// Constructor declaration(s) associated with production(s) of syntax rule rank-specifiers

		//
		// Constructor associated with the following production(s)
		// rank-specifiers -> rank-specifier

		//

		public rank_specifiers (rank_specifier p_rank_specifier) : base ((uint) ProductionID._rank_specifiers_ID, (uint) production_kind.g_rank_specifiers_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_rank_specifier = p_rank_specifier;
		}

		//
		// Constructor associated with the following production(s)
		// rank-specifiers -> rank-specifiers rank-specifier

		//

		public rank_specifiers (rank_specifiers p_rank_specifiers, rank_specifier p_rank_specifier) : base ((uint) ProductionID._rank_specifiers_ID, (uint) production_kind.g_rank_specifiers_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_rank_specifiers = p_rank_specifiers;
			children[1] = m_rank_specifier = p_rank_specifier;
		}

		public rank_specifiers () { }

		// Copy constructor

		public rank_specifiers (rank_specifiers p_rank_specifiers) : base (p_rank_specifiers.id, p_rank_specifiers.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_rank_specifiers.appInfo;
			switch ((production_kind) p_rank_specifiers.kind)
			{
				case production_kind.g_rank_specifiers_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_rank_specifier = (p_rank_specifiers.m_rank_specifier != null) ? new rank_specifier (p_rank_specifiers.m_rank_specifier) : null) != null) m_rank_specifier.parent = this;
					break;
				case production_kind.g_rank_specifiers_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_rank_specifiers = (p_rank_specifiers.m_rank_specifiers != null) ? new rank_specifiers (p_rank_specifiers.m_rank_specifiers) : null) != null) m_rank_specifiers.parent = this;
					if ((children [1] = m_rank_specifier = (p_rank_specifiers.m_rank_specifier != null) ? new rank_specifier (p_rank_specifiers.m_rank_specifier) : null) != null) m_rank_specifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "rank_specifiers" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new rank_specifiers (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_rank_specifier?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule rank-specifiers

		// Content changing function(s) associated with production(s) of syntax rule rank-specifiers

		//
		// Content changing function associated with following production(s)
		// rank-specifiers -> rank-specifier

		//

		public void change(rank_specifier p_rank_specifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_rank_specifiers_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_rank_specifier = p_rank_specifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// rank-specifiers -> rank-specifiers rank-specifier

		//

		public void change(rank_specifiers p_rank_specifiers, rank_specifier p_rank_specifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_rank_specifiers_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_rank_specifiers = p_rank_specifiers;
			children [1] = m_rank_specifier = p_rank_specifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule rank-specifiers
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_rank_specifier != null) && node.m_rank_specifier.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule rank-specifiers

		//
		// emit production tree node associated with any production of syntax rule rank-specifiers
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_rank_specifiers_1:
						// emit syntax tree node associated with production
						// rank-specifiers: rank-specifier

						s += " " + node.m_rank_specifier.Emit (depth - 1);
						break;
					case production_kind.g_rank_specifiers_2:
						// emit syntax tree node associated with production
						// rank-specifiers: rank-specifiers rank-specifier

						s += " " + node.m_rank_specifier.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule rank-specifiers
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "rank_specifiers (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_rank_specifiers_1:
						// emit syntax tree node associated with production
						// rank-specifiers: rank-specifier

						str += node.m_rank_specifier.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_rank_specifiers_2:
						// emit syntax tree node associated with production
						// rank-specifiers: rank-specifiers rank-specifier

						str += ' ';
						str += node.m_rank_specifier.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule rank-specifiers

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					rank_specifiers.production_kind kind = (rank_specifiers.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case rank_specifiers.production_kind.g_rank_specifiers_1:
							// traverse syntax tree node associated with production
							// rank-specifiers: rank-specifier

							node.m_rank_specifier.Visit (visitor, appData);
							break;
						case rank_specifiers.production_kind.g_rank_specifiers_2:
							// traverse syntax tree node associated with production
							// rank-specifiers: rank-specifiers rank-specifier

							node.m_rank_specifier.Visit (visitor, appData);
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
			for (rank_specifiers node = this; node != null; node = node.m_rank_specifiers)
			{
				node.parent = parent;
				node.m_rank_specifier?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule rank-specifiers
		//

		public void _init ()
		{
			m_rank_specifier = null;
			m_rank_specifiers = null;
		}

		public delegate object IteratorDelegate (rank_specifiers p_rank_specifiers, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<rank_specifiers> stack = new Stack<rank_specifiers> ();
			rank_specifiers p_rank_specifiers;
			for (p_rank_specifiers = this; p_rank_specifiers != null; p_rank_specifiers = p_rank_specifiers.m_rank_specifiers)
				stack.Push (p_rank_specifiers);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule rank-specifiers

		// counter of all nodes associated with syntax rule rank-specifiers
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule rank-specifiers
		[DataMember (Name = "m_rank_specifier")] public rank_specifier m_rank_specifier { get; private set; }
		[DataMember (Name = "m_rank_specifiers")] public rank_specifiers m_rank_specifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule rank-specifiers

		// delegate function (callback) prototype associated with syntax rule rank-specifiers
		public delegate bool rank_specifiers_Callback (SyntaxTreeCallbackReason reason, rank_specifiers.production_kind kind, rank_specifiers p_rank_specifiers);

		// event associated with syntax rule rank-specifiers
		public event rank_specifiers_Callback rank_specifiers_Event;

		// event trigger associated with syntax rule rank-specifiers
		public bool Raise_rank_specifiers_Event (SyntaxTreeCallbackReason reason, rank_specifiers.production_kind kind, rank_specifiers p_rank_specifiers)
		{
			bool? status = rank_specifiers_Event?.Invoke (reason, kind, p_rank_specifiers);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule rank-specifiers
		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers
		//

		public void Traverse (rank_specifiers p_rank_specifiers)
		{
			if (p_rank_specifiers.isLocked())
				return;
			if (Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (rank_specifiers.production_kind) p_rank_specifiers.kind, p_rank_specifiers))
				p_rank_specifiers.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					rank_specifiers.production_kind kind = (rank_specifiers.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case rank_specifiers.production_kind.g_rank_specifiers_1:
								// traverse syntax tree node associated with production
								// rank-specifiers: rank-specifier

								if (Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_rank_specifier);
								node.turn_inc ();
								Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case rank_specifiers.production_kind.g_rank_specifiers_2:
								// traverse syntax tree node associated with production
								// rank-specifiers: rank-specifiers rank-specifier

								if (Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_rank_specifier);
								node.turn_inc ();
								Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (rank_specifiers.production_kind) p_rank_specifiers.kind, p_rank_specifiers);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifiers
		//

		public void TraverseCommon (rank_specifiers p_rank_specifiers)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_rank_specifiers.kind, p_rank_specifiers))
				p_rank_specifiers.Iterate (null, (node, appData) =>
				{
					rank_specifiers.production_kind kind = (rank_specifiers.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case rank_specifiers.production_kind.g_rank_specifiers_1:
							// traverse syntax tree node associated with production
							// rank-specifiers: rank-specifier

							TraverseCommon (node.m_rank_specifier);
							break;
						case rank_specifiers.production_kind.g_rank_specifiers_2:
							// traverse syntax tree node associated with production
							// rank-specifiers: rank-specifiers rank-specifier

							TraverseCommon (node.m_rank_specifier);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_rank_specifiers.kind, p_rank_specifiers);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule rank-specifiers

		//
		// create syntax tree node associated with production
		// rank-specifiers: rank-specifier

		//

		public rank_specifiers rank_specifiers_1 (rank_specifier p_rank_specifier)
		{
			rank_specifiers p_rank_specifiers_ref = new rank_specifiers(p_rank_specifier);
			p_rank_specifier.parent = p_rank_specifiers_ref;
			Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, rank_specifiers.production_kind.g_rank_specifiers_1, p_rank_specifiers_ref);
			return p_rank_specifiers_ref;
		}

		//
		// create syntax tree node associated with production
		// rank-specifiers: rank-specifiers rank-specifier

		//

		public rank_specifiers rank_specifiers_2 (rank_specifiers p_rank_specifiers, rank_specifier p_rank_specifier)
		{
			rank_specifiers p_rank_specifiers_ref = new rank_specifiers(p_rank_specifiers, p_rank_specifier);
			p_rank_specifiers.parent = p_rank_specifiers_ref;
			p_rank_specifier.parent = p_rank_specifiers_ref;
			Raise_rank_specifiers_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, rank_specifiers.production_kind.g_rank_specifiers_2, p_rank_specifiers_ref);
			return p_rank_specifiers_ref;
		}
		#endregion
	};
}
