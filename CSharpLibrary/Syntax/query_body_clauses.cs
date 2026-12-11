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
	// class associated with syntax rule query-body-clauses
	//

	[DataContract]
	public class	query_body_clauses : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-body-clauses
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-body-clauses
		{
			g_query_body_clauses_1 = 1,	// query-body-clause

			g_query_body_clauses_2 = 2,	// query-body-clauses query-body-clause

		};
		#endregion
		#region production markers associated with the syntax rule query-body-clauses

		// markers associated with production: query-body-clauses -> query-body-clause

		public enum production_marker_1 : ushort
		{
			m_query_body_clause,
			final
		};

		// markers associated with production: query-body-clauses -> query-body-clauses query-body-clause

		public enum production_marker_2 : ushort
		{
			m_query_body_clauses,
			m_query_body_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-body-clauses

		// Constructor declaration(s) associated with production(s) of syntax rule query-body-clauses

		//
		// Constructor associated with the following production(s)
		// query-body-clauses -> query-body-clause

		//

		public query_body_clauses (query_body_clause p_query_body_clause) : base ((uint) ProductionID._query_body_clauses_ID, (uint) production_kind.g_query_body_clauses_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_query_body_clause = p_query_body_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clauses -> query-body-clauses query-body-clause

		//

		public query_body_clauses (query_body_clauses p_query_body_clauses, query_body_clause p_query_body_clause) : base ((uint) ProductionID._query_body_clauses_ID, (uint) production_kind.g_query_body_clauses_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_query_body_clauses = p_query_body_clauses;
			children[1] = m_query_body_clause = p_query_body_clause;
		}

		public query_body_clauses () { }

		// Copy constructor

		public query_body_clauses (query_body_clauses p_query_body_clauses) : base (p_query_body_clauses.id, p_query_body_clauses.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_body_clauses.appInfo;
			switch ((production_kind) p_query_body_clauses.kind)
			{
				case production_kind.g_query_body_clauses_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_query_body_clause = (p_query_body_clauses.m_query_body_clause != null) ? new query_body_clause (p_query_body_clauses.m_query_body_clause) : null) != null) m_query_body_clause.parent = this;
					break;
				case production_kind.g_query_body_clauses_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_query_body_clauses = (p_query_body_clauses.m_query_body_clauses != null) ? new query_body_clauses (p_query_body_clauses.m_query_body_clauses) : null) != null) m_query_body_clauses.parent = this;
					if ((children [1] = m_query_body_clause = (p_query_body_clauses.m_query_body_clause != null) ? new query_body_clause (p_query_body_clauses.m_query_body_clause) : null) != null) m_query_body_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_body_clauses" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_body_clauses (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_query_body_clause?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-body-clauses

		// Content changing function(s) associated with production(s) of syntax rule query-body-clauses

		//
		// Content changing function associated with following production(s)
		// query-body-clauses -> query-body-clause

		//

		public void change(query_body_clause p_query_body_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clauses_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_query_body_clause = p_query_body_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clauses -> query-body-clauses query-body-clause

		//

		public void change(query_body_clauses p_query_body_clauses, query_body_clause p_query_body_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clauses_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_query_body_clauses = p_query_body_clauses;
			children [1] = m_query_body_clause = p_query_body_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-body-clauses
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_query_body_clause != null) && node.m_query_body_clause.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-body-clauses

		//
		// emit production tree node associated with any production of syntax rule query-body-clauses
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_query_body_clauses_1:
						// emit syntax tree node associated with production
						// query-body-clauses: query-body-clause

						s += " " + node.m_query_body_clause.Emit (depth - 1);
						break;
					case production_kind.g_query_body_clauses_2:
						// emit syntax tree node associated with production
						// query-body-clauses: query-body-clauses query-body-clause

						s += " " + node.m_query_body_clause.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-body-clauses
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "query_body_clauses (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_query_body_clauses_1:
						// emit syntax tree node associated with production
						// query-body-clauses: query-body-clause

						str += node.m_query_body_clause.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_query_body_clauses_2:
						// emit syntax tree node associated with production
						// query-body-clauses: query-body-clauses query-body-clause

						str += ' ';
						str += node.m_query_body_clause.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-body-clauses

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clauses with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					query_body_clauses.production_kind kind = (query_body_clauses.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case query_body_clauses.production_kind.g_query_body_clauses_1:
							// traverse syntax tree node associated with production
							// query-body-clauses: query-body-clause

							node.m_query_body_clause.Visit (visitor, appData);
							break;
						case query_body_clauses.production_kind.g_query_body_clauses_2:
							// traverse syntax tree node associated with production
							// query-body-clauses: query-body-clauses query-body-clause

							node.m_query_body_clause.Visit (visitor, appData);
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
			for (query_body_clauses node = this; node != null; node = node.m_query_body_clauses)
			{
				node.parent = parent;
				node.m_query_body_clause?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule query-body-clauses
		//

		public void _init ()
		{
			m_query_body_clause = null;
			m_query_body_clauses = null;
		}

		public delegate object IteratorDelegate (query_body_clauses p_query_body_clauses, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<query_body_clauses> stack = new Stack<query_body_clauses> ();
			query_body_clauses p_query_body_clauses;
			for (p_query_body_clauses = this; p_query_body_clauses != null; p_query_body_clauses = p_query_body_clauses.m_query_body_clauses)
				stack.Push (p_query_body_clauses);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-body-clauses

		// counter of all nodes associated with syntax rule query-body-clauses
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-body-clauses
		[DataMember (Name = "m_query_body_clause")] public query_body_clause m_query_body_clause { get; private set; }
		[DataMember (Name = "m_query_body_clauses")] public query_body_clauses m_query_body_clauses { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-body-clauses

		// delegate function (callback) prototype associated with syntax rule query-body-clauses
		public delegate bool query_body_clauses_Callback (SyntaxTreeCallbackReason reason, query_body_clauses.production_kind kind, query_body_clauses p_query_body_clauses);

		// event associated with syntax rule query-body-clauses
		public event query_body_clauses_Callback query_body_clauses_Event;

		// event trigger associated with syntax rule query-body-clauses
		public bool Raise_query_body_clauses_Event (SyntaxTreeCallbackReason reason, query_body_clauses.production_kind kind, query_body_clauses p_query_body_clauses)
		{
			bool? status = query_body_clauses_Event?.Invoke (reason, kind, p_query_body_clauses);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-body-clauses
		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clauses
		//

		public void Traverse (query_body_clauses p_query_body_clauses)
		{
			if (p_query_body_clauses.isLocked())
				return;
			if (Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (query_body_clauses.production_kind) p_query_body_clauses.kind, p_query_body_clauses))
				p_query_body_clauses.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					query_body_clauses.production_kind kind = (query_body_clauses.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case query_body_clauses.production_kind.g_query_body_clauses_1:
								// traverse syntax tree node associated with production
								// query-body-clauses: query-body-clause

								if (Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_query_body_clause);
								node.turn_inc ();
								Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case query_body_clauses.production_kind.g_query_body_clauses_2:
								// traverse syntax tree node associated with production
								// query-body-clauses: query-body-clauses query-body-clause

								if (Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_query_body_clause);
								node.turn_inc ();
								Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (query_body_clauses.production_kind) p_query_body_clauses.kind, p_query_body_clauses);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clauses
		//

		public void TraverseCommon (query_body_clauses p_query_body_clauses)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_query_body_clauses.kind, p_query_body_clauses))
				p_query_body_clauses.Iterate (null, (node, appData) =>
				{
					query_body_clauses.production_kind kind = (query_body_clauses.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case query_body_clauses.production_kind.g_query_body_clauses_1:
							// traverse syntax tree node associated with production
							// query-body-clauses: query-body-clause

							TraverseCommon (node.m_query_body_clause);
							break;
						case query_body_clauses.production_kind.g_query_body_clauses_2:
							// traverse syntax tree node associated with production
							// query-body-clauses: query-body-clauses query-body-clause

							TraverseCommon (node.m_query_body_clause);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_query_body_clauses.kind, p_query_body_clauses);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-body-clauses

		//
		// create syntax tree node associated with production
		// query-body-clauses: query-body-clause

		//

		public query_body_clauses query_body_clauses_1 (query_body_clause p_query_body_clause)
		{
			query_body_clauses p_query_body_clauses_ref = new query_body_clauses(p_query_body_clause);
			p_query_body_clause.parent = p_query_body_clauses_ref;
			Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clauses.production_kind.g_query_body_clauses_1, p_query_body_clauses_ref);
			return p_query_body_clauses_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clauses: query-body-clauses query-body-clause

		//

		public query_body_clauses query_body_clauses_2 (query_body_clauses p_query_body_clauses, query_body_clause p_query_body_clause)
		{
			query_body_clauses p_query_body_clauses_ref = new query_body_clauses(p_query_body_clauses, p_query_body_clause);
			p_query_body_clauses.parent = p_query_body_clauses_ref;
			p_query_body_clause.parent = p_query_body_clauses_ref;
			Raise_query_body_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clauses.production_kind.g_query_body_clauses_2, p_query_body_clauses_ref);
			return p_query_body_clauses_ref;
		}
		#endregion
	};
}
