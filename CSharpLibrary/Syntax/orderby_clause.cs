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
	// class associated with syntax rule orderby-clause
	//

	[DataContract]
	public class	orderby_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule orderby-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule orderby-clause
		{
			g_orderby_clause_1 = 1,	// orderby orderings

		};
		#endregion
		#region production markers associated with the syntax rule orderby-clause

		// markers associated with production: orderby-clause -> orderby orderings

		public enum production_marker_1 : ushort
		{
			m_orderings,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule orderby-clause

		// Constructor declaration(s) associated with production(s) of syntax rule orderby-clause

		//
		// Constructor associated with the following production(s)
		// orderby-clause -> orderby orderings

		//

		public orderby_clause (SyntaxTreeToken p_token, orderings p_orderings) : base ((uint) ProductionID._orderby_clause_ID, (uint) production_kind.g_orderby_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_orderby = p_token;
			children[1] = m_orderings = p_orderings;
		}

		public orderby_clause () { }

		// Copy constructor

		public orderby_clause (orderby_clause p_orderby_clause) : base (p_orderby_clause.id, p_orderby_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_orderby_clause.appInfo;
			switch ((production_kind) p_orderby_clause.kind)
			{
				case production_kind.g_orderby_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_orderby = (p_orderby_clause.m_orderby != null) ? new SyntaxTreeToken (p_orderby_clause.m_orderby) : null) != null) m_orderby.parent = this;
					if ((children [1] = m_orderings = (p_orderby_clause.m_orderings != null) ? new orderings (p_orderby_clause.m_orderings) : null) != null) m_orderings.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "orderby_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new orderby_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_orderby?.Dispose ();
			m_orderings?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule orderby-clause

		// Content changing function(s) associated with production(s) of syntax rule orderby-clause

		//
		// Content changing function associated with following production(s)
		// orderby-clause -> orderby orderings

		//

		public void change(SyntaxTreeToken p_token, orderings p_orderings)
		{
			_init ();
			this.kind = (uint) production_kind.g_orderby_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_orderby = p_token;
			children [1] = m_orderings = p_orderings;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule orderby-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_orderby != null) && m_orderby.checkInclusion (element) ||
				(m_orderings != null) && m_orderings.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule orderby-clause

		//
		// emit production tree node associated with any production of syntax rule orderby-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_orderby_clause_1:
					// emit syntax tree node associated with production
					// orderby-clause: orderby orderings

					s += m_orderby.Emit (depth - 1);
					s += " ";
					s += m_orderings.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule orderby-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "orderby_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_orderby_clause_1:
					// emit syntax tree node associated with production
					// orderby-clause: orderby orderings

					s += "orderby";
					s += ' ';
					s += m_orderings.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule orderby-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule orderby-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			orderby_clause.production_kind kind = (orderby_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case orderby_clause.production_kind.g_orderby_clause_1:
					// traverse syntax tree node associated with production
					// orderby-clause: orderby orderings

						m_orderby.Visit (visitor, appData);
						m_orderings.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_orderby?.reparent (this);
			m_orderings?.reparent (this);
		}

		//
		// initialize object associated with syntax rule orderby-clause
		//

		public void _init ()
		{
			m_orderby = null;
			m_orderings = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule orderby-clause

		// counter of all nodes associated with syntax rule orderby-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule orderby-clause
		[DataMember (Name = "m_orderby")] public SyntaxTreeToken m_orderby { get; private set; }
		[DataMember (Name = "m_orderings")] public orderings m_orderings { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule orderby-clause

		// delegate function (callback) prototype associated with syntax rule orderby-clause
		public delegate bool orderby_clause_Callback (SyntaxTreeCallbackReason reason, orderby_clause.production_kind kind, orderby_clause p_orderby_clause);

		// event associated with syntax rule orderby-clause
		public event orderby_clause_Callback orderby_clause_Event;

		// event trigger associated with syntax rule orderby-clause
		public bool Raise_orderby_clause_Event (SyntaxTreeCallbackReason reason, orderby_clause.production_kind kind, orderby_clause p_orderby_clause)
		{
			bool? status = orderby_clause_Event?.Invoke (reason, kind, p_orderby_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule orderby-clause
		//
		// traverse syntax tree node associated with any production of syntax rule orderby-clause
		//

		public void Traverse (orderby_clause p_orderby_clause)
		{
			if (p_orderby_clause.isLocked())
				return;
			p_orderby_clause.dolock();
			orderby_clause.production_kind kind = (orderby_clause.production_kind) p_orderby_clause.kind;
			p_orderby_clause.turn_reset ();
			if (Raise_orderby_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_orderby_clause))
			switch (kind)
			{
				case orderby_clause.production_kind.g_orderby_clause_1:
					// traverse syntax tree node associated with production
					// orderby-clause: orderby orderings

					if (Raise_orderby_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_orderby_clause))
						Traverse (p_orderby_clause.m_orderings);
					p_orderby_clause.turn_inc ();
					Raise_orderby_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_orderby_clause);
				break;
			}
			Raise_orderby_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_orderby_clause);
			p_orderby_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule orderby-clause
		//

		public void TraverseCommon (orderby_clause p_orderby_clause)
		{
			orderby_clause.production_kind kind = (orderby_clause.production_kind) p_orderby_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_orderby_clause))
			switch (kind)
			{
				case orderby_clause.production_kind.g_orderby_clause_1:
					// traverse syntax tree node associated with production
					// orderby-clause: orderby orderings

						TraverseCommon (p_orderby_clause.m_orderby);
						TraverseCommon (p_orderby_clause.m_orderings);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_orderby_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule orderby-clause

		//
		// create syntax tree node associated with production
		// orderby-clause: orderby orderings

		//

		public orderby_clause orderby_clause_1 (SyntaxTreeToken p_token, orderings p_orderings)
		{
			orderby_clause p_orderby_clause_ref = new orderby_clause(p_token, p_orderings);
			p_token.parent = p_orderby_clause_ref;
			p_orderings.parent = p_orderby_clause_ref;
			Raise_orderby_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, orderby_clause.production_kind.g_orderby_clause_1, p_orderby_clause_ref);
			return p_orderby_clause_ref;
		}
		#endregion
	};
}
