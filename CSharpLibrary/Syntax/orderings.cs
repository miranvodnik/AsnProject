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
	// class associated with syntax rule orderings
	//

	[DataContract]
	public class	orderings : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule orderings
		public enum production_kind : ushort	// enumerated production(s) of syntax rule orderings
		{
			g_orderings_1 = 1,	// ordering

			g_orderings_2 = 2,	// orderings ',' ordering Left

		};
		#endregion
		#region production markers associated with the syntax rule orderings

		// markers associated with production: orderings -> ordering

		public enum production_marker_1 : ushort
		{
			m_ordering,
			final
		};

		// markers associated with production: orderings -> orderings ',' ordering Left

		public enum production_marker_2 : ushort
		{
			m_orderings,
			m_ordering,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule orderings

		// Constructor declaration(s) associated with production(s) of syntax rule orderings

		//
		// Constructor associated with the following production(s)
		// orderings -> ordering

		//

		public orderings (ordering p_ordering) : base ((uint) ProductionID._orderings_ID, (uint) production_kind.g_orderings_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ordering = p_ordering;
		}

		//
		// Constructor associated with the following production(s)
		// orderings -> orderings ',' ordering Left

		//

		public orderings (orderings p_orderings, SyntaxTreeToken p_token, ordering p_ordering) : base ((uint) ProductionID._orderings_ID, (uint) production_kind.g_orderings_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_orderings = p_orderings;
			children[1] = m_comma = p_token;
			children[2] = m_ordering = p_ordering;
		}

		public orderings () { }

		// Copy constructor

		public orderings (orderings p_orderings) : base (p_orderings.id, p_orderings.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_orderings.appInfo;
			switch ((production_kind) p_orderings.kind)
			{
				case production_kind.g_orderings_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ordering = (p_orderings.m_ordering != null) ? new ordering (p_orderings.m_ordering) : null) != null) m_ordering.parent = this;
					break;
				case production_kind.g_orderings_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_orderings = (p_orderings.m_orderings != null) ? new orderings (p_orderings.m_orderings) : null) != null) m_orderings.parent = this;
					if ((children [1] = m_comma = (p_orderings.m_comma != null) ? new SyntaxTreeToken (p_orderings.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_ordering = (p_orderings.m_ordering != null) ? new ordering (p_orderings.m_ordering) : null) != null) m_ordering.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "orderings" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new orderings (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_ordering?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule orderings

		// Content changing function(s) associated with production(s) of syntax rule orderings

		//
		// Content changing function associated with following production(s)
		// orderings -> ordering

		//

		public void change(ordering p_ordering)
		{
			_init ();
			this.kind = (uint) production_kind.g_orderings_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ordering = p_ordering;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// orderings -> orderings ',' ordering Left

		//

		public void change(orderings p_orderings, SyntaxTreeToken p_token, ordering p_ordering)
		{
			_init ();
			this.kind = (uint) production_kind.g_orderings_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_orderings = p_orderings;
			children [1] = m_comma = p_token;
			children [2] = m_ordering = p_ordering;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule orderings
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_ordering != null) && node.m_ordering.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule orderings

		//
		// emit production tree node associated with any production of syntax rule orderings
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_orderings_1:
						// emit syntax tree node associated with production
						// orderings: ordering

						s += " " + node.m_ordering.Emit (depth - 1);
						break;
					case production_kind.g_orderings_2:
						// emit syntax tree node associated with production
						// orderings: orderings ',' ordering Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_ordering.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule orderings
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "orderings (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_orderings_1:
						// emit syntax tree node associated with production
						// orderings: ordering

						str += node.m_ordering.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_orderings_2:
						// emit syntax tree node associated with production
						// orderings: orderings ',' ordering Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_ordering.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule orderings

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule orderings with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					orderings.production_kind kind = (orderings.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case orderings.production_kind.g_orderings_1:
							// traverse syntax tree node associated with production
							// orderings: ordering

							node.m_ordering.Visit (visitor, appData);
							break;
						case orderings.production_kind.g_orderings_2:
							// traverse syntax tree node associated with production
							// orderings: orderings ',' ordering Left

							node.m_comma.Visit (visitor, appData);
							node.m_ordering.Visit (visitor, appData);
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
			for (orderings node = this; node != null; node = node.m_orderings)
			{
				node.parent = parent;
				node.m_ordering?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule orderings
		//

		public void _init ()
		{
			m_ordering = null;
			m_orderings = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (orderings p_orderings, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<orderings> stack = new Stack<orderings> ();
			orderings p_orderings;
			for (p_orderings = this; p_orderings != null; p_orderings = p_orderings.m_orderings)
				stack.Push (p_orderings);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule orderings

		// counter of all nodes associated with syntax rule orderings
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule orderings
		[DataMember (Name = "m_ordering")] public ordering m_ordering { get; private set; }
		[DataMember (Name = "m_orderings")] public orderings m_orderings { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule orderings

		// delegate function (callback) prototype associated with syntax rule orderings
		public delegate bool orderings_Callback (SyntaxTreeCallbackReason reason, orderings.production_kind kind, orderings p_orderings);

		// event associated with syntax rule orderings
		public event orderings_Callback orderings_Event;

		// event trigger associated with syntax rule orderings
		public bool Raise_orderings_Event (SyntaxTreeCallbackReason reason, orderings.production_kind kind, orderings p_orderings)
		{
			bool? status = orderings_Event?.Invoke (reason, kind, p_orderings);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule orderings
		//
		// traverse syntax tree node associated with any production of syntax rule orderings
		//

		public void Traverse (orderings p_orderings)
		{
			if (p_orderings.isLocked())
				return;
			if (Raise_orderings_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (orderings.production_kind) p_orderings.kind, p_orderings))
				p_orderings.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					orderings.production_kind kind = (orderings.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case orderings.production_kind.g_orderings_1:
								// traverse syntax tree node associated with production
								// orderings: ordering

								if (Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_ordering);
								node.turn_inc ();
								Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case orderings.production_kind.g_orderings_2:
								// traverse syntax tree node associated with production
								// orderings: orderings ',' ordering Left

								if (Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_ordering);
								node.turn_inc ();
								Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_orderings_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_orderings_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (orderings.production_kind) p_orderings.kind, p_orderings);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule orderings
		//

		public void TraverseCommon (orderings p_orderings)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_orderings.kind, p_orderings))
				p_orderings.Iterate (null, (node, appData) =>
				{
					orderings.production_kind kind = (orderings.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case orderings.production_kind.g_orderings_1:
							// traverse syntax tree node associated with production
							// orderings: ordering

							TraverseCommon (node.m_ordering);
							break;
						case orderings.production_kind.g_orderings_2:
							// traverse syntax tree node associated with production
							// orderings: orderings ',' ordering Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_ordering);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_orderings.kind, p_orderings);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule orderings

		//
		// create syntax tree node associated with production
		// orderings: ordering

		//

		public orderings orderings_1 (ordering p_ordering)
		{
			orderings p_orderings_ref = new orderings(p_ordering);
			p_ordering.parent = p_orderings_ref;
			Raise_orderings_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, orderings.production_kind.g_orderings_1, p_orderings_ref);
			return p_orderings_ref;
		}

		//
		// create syntax tree node associated with production
		// orderings: orderings ',' ordering Left

		//

		public orderings orderings_2 (orderings p_orderings, SyntaxTreeToken p_token, ordering p_ordering)
		{
			orderings p_orderings_ref = new orderings(p_orderings, p_token, p_ordering);
			p_orderings.parent = p_orderings_ref;
			p_token.parent = p_orderings_ref;
			p_ordering.parent = p_orderings_ref;
			Raise_orderings_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, orderings.production_kind.g_orderings_2, p_orderings_ref);
			return p_orderings_ref;
		}
		#endregion
	};
}
