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
	// class associated with syntax rule query-body-clause
	//

	[DataContract]
	public class	query_body_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-body-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-body-clause
		{
			g_query_body_clause_1 = 1,	// from-clause

			g_query_body_clause_2 = 2,	// let-clause

			g_query_body_clause_3 = 3,	// where-clause

			g_query_body_clause_4 = 4,	// join-clause

			g_query_body_clause_5 = 5,	// join-into-clause

			g_query_body_clause_6 = 6,	// orderby-clause

		};
		#endregion
		#region production markers associated with the syntax rule query-body-clause

		// markers associated with production: query-body-clause -> from-clause

		public enum production_marker_1 : ushort
		{
			m_from_clause,
			final
		};

		// markers associated with production: query-body-clause -> let-clause

		public enum production_marker_2 : ushort
		{
			m_let_clause,
			final
		};

		// markers associated with production: query-body-clause -> where-clause

		public enum production_marker_3 : ushort
		{
			m_where_clause,
			final
		};

		// markers associated with production: query-body-clause -> join-clause

		public enum production_marker_4 : ushort
		{
			m_join_clause,
			final
		};

		// markers associated with production: query-body-clause -> join-into-clause

		public enum production_marker_5 : ushort
		{
			m_join_into_clause,
			final
		};

		// markers associated with production: query-body-clause -> orderby-clause

		public enum production_marker_6 : ushort
		{
			m_orderby_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-body-clause

		// Constructor declaration(s) associated with production(s) of syntax rule query-body-clause

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> from-clause

		//

		public query_body_clause (from_clause p_from_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_from_clause = p_from_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> let-clause

		//

		public query_body_clause (let_clause p_let_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_let_clause = p_let_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> where-clause

		//

		public query_body_clause (where_clause p_where_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_where_clause = p_where_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> join-clause

		//

		public query_body_clause (join_clause p_join_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_join_clause = p_join_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> join-into-clause

		//

		public query_body_clause (join_into_clause p_join_into_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_join_into_clause = p_join_into_clause;
		}

		//
		// Constructor associated with the following production(s)
		// query-body-clause -> orderby-clause

		//

		public query_body_clause (orderby_clause p_orderby_clause) : base ((uint) ProductionID._query_body_clause_ID, (uint) production_kind.g_query_body_clause_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_orderby_clause = p_orderby_clause;
		}

		public query_body_clause () { }

		// Copy constructor

		public query_body_clause (query_body_clause p_query_body_clause) : base (p_query_body_clause.id, p_query_body_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_body_clause.appInfo;
			switch ((production_kind) p_query_body_clause.kind)
			{
				case production_kind.g_query_body_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_from_clause = (p_query_body_clause.m_from_clause != null) ? new from_clause (p_query_body_clause.m_from_clause) : null) != null) m_from_clause.parent = this;
					break;
				case production_kind.g_query_body_clause_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_let_clause = (p_query_body_clause.m_let_clause != null) ? new let_clause (p_query_body_clause.m_let_clause) : null) != null) m_let_clause.parent = this;
					break;
				case production_kind.g_query_body_clause_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_where_clause = (p_query_body_clause.m_where_clause != null) ? new where_clause (p_query_body_clause.m_where_clause) : null) != null) m_where_clause.parent = this;
					break;
				case production_kind.g_query_body_clause_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_join_clause = (p_query_body_clause.m_join_clause != null) ? new join_clause (p_query_body_clause.m_join_clause) : null) != null) m_join_clause.parent = this;
					break;
				case production_kind.g_query_body_clause_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_join_into_clause = (p_query_body_clause.m_join_into_clause != null) ? new join_into_clause (p_query_body_clause.m_join_into_clause) : null) != null) m_join_into_clause.parent = this;
					break;
				case production_kind.g_query_body_clause_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_orderby_clause = (p_query_body_clause.m_orderby_clause != null) ? new orderby_clause (p_query_body_clause.m_orderby_clause) : null) != null) m_orderby_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_body_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_body_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_from_clause?.Dispose ();
			m_let_clause?.Dispose ();
			m_where_clause?.Dispose ();
			m_join_clause?.Dispose ();
			m_join_into_clause?.Dispose ();
			m_orderby_clause?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-body-clause

		// Content changing function(s) associated with production(s) of syntax rule query-body-clause

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> from-clause

		//

		public void change(from_clause p_from_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_from_clause = p_from_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> let-clause

		//

		public void change(let_clause p_let_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_let_clause = p_let_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> where-clause

		//

		public void change(where_clause p_where_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_where_clause = p_where_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> join-clause

		//

		public void change(join_clause p_join_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_join_clause = p_join_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> join-into-clause

		//

		public void change(join_into_clause p_join_into_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_join_into_clause = p_join_into_clause;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// query-body-clause -> orderby-clause

		//

		public void change(orderby_clause p_orderby_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_clause_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_orderby_clause = p_orderby_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-body-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_from_clause != null) && m_from_clause.checkInclusion (element) ||
				(m_let_clause != null) && m_let_clause.checkInclusion (element) ||
				(m_where_clause != null) && m_where_clause.checkInclusion (element) ||
				(m_join_clause != null) && m_join_clause.checkInclusion (element) ||
				(m_join_into_clause != null) && m_join_into_clause.checkInclusion (element) ||
				(m_orderby_clause != null) && m_orderby_clause.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-body-clause

		//
		// emit production tree node associated with any production of syntax rule query-body-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_query_body_clause_1:
					// emit syntax tree node associated with production
					// query-body-clause: from-clause

					s += m_from_clause.Emit (depth - 1);
				break;
				case production_kind.g_query_body_clause_2:
					// emit syntax tree node associated with production
					// query-body-clause: let-clause

					s += m_let_clause.Emit (depth - 1);
				break;
				case production_kind.g_query_body_clause_3:
					// emit syntax tree node associated with production
					// query-body-clause: where-clause

					s += m_where_clause.Emit (depth - 1);
				break;
				case production_kind.g_query_body_clause_4:
					// emit syntax tree node associated with production
					// query-body-clause: join-clause

					s += m_join_clause.Emit (depth - 1);
				break;
				case production_kind.g_query_body_clause_5:
					// emit syntax tree node associated with production
					// query-body-clause: join-into-clause

					s += m_join_into_clause.Emit (depth - 1);
				break;
				case production_kind.g_query_body_clause_6:
					// emit syntax tree node associated with production
					// query-body-clause: orderby-clause

					s += m_orderby_clause.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-body-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "query_body_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_query_body_clause_1:
					// emit syntax tree node associated with production
					// query-body-clause: from-clause

					s += m_from_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_query_body_clause_2:
					// emit syntax tree node associated with production
					// query-body-clause: let-clause

					s += m_let_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_query_body_clause_3:
					// emit syntax tree node associated with production
					// query-body-clause: where-clause

					s += m_where_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_query_body_clause_4:
					// emit syntax tree node associated with production
					// query-body-clause: join-clause

					s += m_join_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_query_body_clause_5:
					// emit syntax tree node associated with production
					// query-body-clause: join-into-clause

					s += m_join_into_clause.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_query_body_clause_6:
					// emit syntax tree node associated with production
					// query-body-clause: orderby-clause

					s += m_orderby_clause.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-body-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			query_body_clause.production_kind kind = (query_body_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case query_body_clause.production_kind.g_query_body_clause_1:
					// traverse syntax tree node associated with production
					// query-body-clause: from-clause

						m_from_clause.Visit (visitor, appData);
				break;
				case query_body_clause.production_kind.g_query_body_clause_2:
					// traverse syntax tree node associated with production
					// query-body-clause: let-clause

						m_let_clause.Visit (visitor, appData);
				break;
				case query_body_clause.production_kind.g_query_body_clause_3:
					// traverse syntax tree node associated with production
					// query-body-clause: where-clause

						m_where_clause.Visit (visitor, appData);
				break;
				case query_body_clause.production_kind.g_query_body_clause_4:
					// traverse syntax tree node associated with production
					// query-body-clause: join-clause

						m_join_clause.Visit (visitor, appData);
				break;
				case query_body_clause.production_kind.g_query_body_clause_5:
					// traverse syntax tree node associated with production
					// query-body-clause: join-into-clause

						m_join_into_clause.Visit (visitor, appData);
				break;
				case query_body_clause.production_kind.g_query_body_clause_6:
					// traverse syntax tree node associated with production
					// query-body-clause: orderby-clause

						m_orderby_clause.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_from_clause?.reparent (this);
			m_let_clause?.reparent (this);
			m_where_clause?.reparent (this);
			m_join_clause?.reparent (this);
			m_join_into_clause?.reparent (this);
			m_orderby_clause?.reparent (this);
		}

		//
		// initialize object associated with syntax rule query-body-clause
		//

		public void _init ()
		{
			m_from_clause = null;
			m_let_clause = null;
			m_where_clause = null;
			m_join_clause = null;
			m_join_into_clause = null;
			m_orderby_clause = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-body-clause

		// counter of all nodes associated with syntax rule query-body-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-body-clause
		[DataMember (Name = "m_from_clause")] public from_clause m_from_clause { get; private set; }
		[DataMember (Name = "m_let_clause")] public let_clause m_let_clause { get; private set; }
		[DataMember (Name = "m_where_clause")] public where_clause m_where_clause { get; private set; }
		[DataMember (Name = "m_join_clause")] public join_clause m_join_clause { get; private set; }
		[DataMember (Name = "m_join_into_clause")] public join_into_clause m_join_into_clause { get; private set; }
		[DataMember (Name = "m_orderby_clause")] public orderby_clause m_orderby_clause { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-body-clause

		// delegate function (callback) prototype associated with syntax rule query-body-clause
		public delegate bool query_body_clause_Callback (SyntaxTreeCallbackReason reason, query_body_clause.production_kind kind, query_body_clause p_query_body_clause);

		// event associated with syntax rule query-body-clause
		public event query_body_clause_Callback query_body_clause_Event;

		// event trigger associated with syntax rule query-body-clause
		public bool Raise_query_body_clause_Event (SyntaxTreeCallbackReason reason, query_body_clause.production_kind kind, query_body_clause p_query_body_clause)
		{
			bool? status = query_body_clause_Event?.Invoke (reason, kind, p_query_body_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-body-clause
		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clause
		//

		public void Traverse (query_body_clause p_query_body_clause)
		{
			if (p_query_body_clause.isLocked())
				return;
			p_query_body_clause.dolock();
			query_body_clause.production_kind kind = (query_body_clause.production_kind) p_query_body_clause.kind;
			p_query_body_clause.turn_reset ();
			if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_query_body_clause))
			switch (kind)
			{
				case query_body_clause.production_kind.g_query_body_clause_1:
					// traverse syntax tree node associated with production
					// query-body-clause: from-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_from_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_2:
					// traverse syntax tree node associated with production
					// query-body-clause: let-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_let_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_3:
					// traverse syntax tree node associated with production
					// query-body-clause: where-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_where_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_4:
					// traverse syntax tree node associated with production
					// query-body-clause: join-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_join_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_5:
					// traverse syntax tree node associated with production
					// query-body-clause: join-into-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_join_into_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_6:
					// traverse syntax tree node associated with production
					// query-body-clause: orderby-clause

					if (Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause))
						Traverse (p_query_body_clause.m_orderby_clause);
					p_query_body_clause.turn_inc ();
					Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body_clause);
				break;
			}
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_query_body_clause);
			p_query_body_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-body-clause
		//

		public void TraverseCommon (query_body_clause p_query_body_clause)
		{
			query_body_clause.production_kind kind = (query_body_clause.production_kind) p_query_body_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_query_body_clause))
			switch (kind)
			{
				case query_body_clause.production_kind.g_query_body_clause_1:
					// traverse syntax tree node associated with production
					// query-body-clause: from-clause

						TraverseCommon (p_query_body_clause.m_from_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_2:
					// traverse syntax tree node associated with production
					// query-body-clause: let-clause

						TraverseCommon (p_query_body_clause.m_let_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_3:
					// traverse syntax tree node associated with production
					// query-body-clause: where-clause

						TraverseCommon (p_query_body_clause.m_where_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_4:
					// traverse syntax tree node associated with production
					// query-body-clause: join-clause

						TraverseCommon (p_query_body_clause.m_join_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_5:
					// traverse syntax tree node associated with production
					// query-body-clause: join-into-clause

						TraverseCommon (p_query_body_clause.m_join_into_clause);
				break;
				case query_body_clause.production_kind.g_query_body_clause_6:
					// traverse syntax tree node associated with production
					// query-body-clause: orderby-clause

						TraverseCommon (p_query_body_clause.m_orderby_clause);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_query_body_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-body-clause

		//
		// create syntax tree node associated with production
		// query-body-clause: from-clause

		//

		public query_body_clause query_body_clause_1 (from_clause p_from_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_from_clause);
			p_from_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_1, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clause: let-clause

		//

		public query_body_clause query_body_clause_2 (let_clause p_let_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_let_clause);
			p_let_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_2, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clause: where-clause

		//

		public query_body_clause query_body_clause_3 (where_clause p_where_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_where_clause);
			p_where_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_3, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clause: join-clause

		//

		public query_body_clause query_body_clause_4 (join_clause p_join_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_join_clause);
			p_join_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_4, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clause: join-into-clause

		//

		public query_body_clause query_body_clause_5 (join_into_clause p_join_into_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_join_into_clause);
			p_join_into_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_5, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// query-body-clause: orderby-clause

		//

		public query_body_clause query_body_clause_6 (orderby_clause p_orderby_clause)
		{
			query_body_clause p_query_body_clause_ref = new query_body_clause(p_orderby_clause);
			p_orderby_clause.parent = p_query_body_clause_ref;
			Raise_query_body_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body_clause.production_kind.g_query_body_clause_6, p_query_body_clause_ref);
			return p_query_body_clause_ref;
		}
		#endregion
	};
}
