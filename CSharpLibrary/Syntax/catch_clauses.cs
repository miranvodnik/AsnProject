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
	// class associated with syntax rule catch-clauses
	//

	[DataContract]
	public class	catch_clauses : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule catch-clauses
		public enum production_kind : ushort	// enumerated production(s) of syntax rule catch-clauses
		{
			g_catch_clauses_1 = 1,	// specific-catch-clauses

			g_catch_clauses_2 = 2,	// specific-catch-clauses-optional general-catch-clause

		};
		#endregion
		#region production markers associated with the syntax rule catch-clauses

		// markers associated with production: catch-clauses -> specific-catch-clauses

		public enum production_marker_1 : ushort
		{
			m_specific_catch_clauses,
			final
		};

		// markers associated with production: catch-clauses -> specific-catch-clauses-optional general-catch-clause

		public enum production_marker_2 : ushort
		{
			m_specific_catch_clauses_optional,
			m_general_catch_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule catch-clauses

		// Constructor declaration(s) associated with production(s) of syntax rule catch-clauses

		//
		// Constructor associated with the following production(s)
		// catch-clauses -> specific-catch-clauses

		//

		public catch_clauses (specific_catch_clauses p_specific_catch_clauses) : base ((uint) ProductionID._catch_clauses_ID, (uint) production_kind.g_catch_clauses_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_specific_catch_clauses = p_specific_catch_clauses;
		}

		//
		// Constructor associated with the following production(s)
		// catch-clauses -> specific-catch-clauses-optional general-catch-clause

		//

		public catch_clauses (specific_catch_clauses_optional p_specific_catch_clauses_optional, general_catch_clause p_general_catch_clause) : base ((uint) ProductionID._catch_clauses_ID, (uint) production_kind.g_catch_clauses_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_specific_catch_clauses_optional = p_specific_catch_clauses_optional;
			children[1] = m_general_catch_clause = p_general_catch_clause;
		}

		public catch_clauses () { }

		// Copy constructor

		public catch_clauses (catch_clauses p_catch_clauses) : base (p_catch_clauses.id, p_catch_clauses.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_catch_clauses.appInfo;
			switch ((production_kind) p_catch_clauses.kind)
			{
				case production_kind.g_catch_clauses_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_specific_catch_clauses = (p_catch_clauses.m_specific_catch_clauses != null) ? new specific_catch_clauses (p_catch_clauses.m_specific_catch_clauses) : null) != null) m_specific_catch_clauses.parent = this;
					break;
				case production_kind.g_catch_clauses_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_specific_catch_clauses_optional = (p_catch_clauses.m_specific_catch_clauses_optional != null) ? new specific_catch_clauses_optional (p_catch_clauses.m_specific_catch_clauses_optional) : null) != null) m_specific_catch_clauses_optional.parent = this;
					if ((children [1] = m_general_catch_clause = (p_catch_clauses.m_general_catch_clause != null) ? new general_catch_clause (p_catch_clauses.m_general_catch_clause) : null) != null) m_general_catch_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "catch_clauses" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new catch_clauses (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_specific_catch_clauses?.Dispose ();
			m_specific_catch_clauses_optional?.Dispose ();
			m_general_catch_clause?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule catch-clauses

		// Content changing function(s) associated with production(s) of syntax rule catch-clauses

		//
		// Content changing function associated with following production(s)
		// catch-clauses -> specific-catch-clauses

		//

		public void change(specific_catch_clauses p_specific_catch_clauses)
		{
			_init ();
			this.kind = (uint) production_kind.g_catch_clauses_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_specific_catch_clauses = p_specific_catch_clauses;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// catch-clauses -> specific-catch-clauses-optional general-catch-clause

		//

		public void change(specific_catch_clauses_optional p_specific_catch_clauses_optional, general_catch_clause p_general_catch_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_catch_clauses_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_specific_catch_clauses_optional = p_specific_catch_clauses_optional;
			children [1] = m_general_catch_clause = p_general_catch_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule catch-clauses
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_specific_catch_clauses != null) && m_specific_catch_clauses.checkInclusion (element) ||
				(m_specific_catch_clauses_optional != null) && m_specific_catch_clauses_optional.checkInclusion (element) ||
				(m_general_catch_clause != null) && m_general_catch_clause.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule catch-clauses

		//
		// emit production tree node associated with any production of syntax rule catch-clauses
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_catch_clauses_1:
					// emit syntax tree node associated with production
					// catch-clauses: specific-catch-clauses

					s += m_specific_catch_clauses.Emit (depth - 1);
				break;
				case production_kind.g_catch_clauses_2:
					// emit syntax tree node associated with production
					// catch-clauses: specific-catch-clauses-optional general-catch-clause

					s += m_specific_catch_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_general_catch_clause.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule catch-clauses
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "catch_clauses (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_catch_clauses_1:
					// emit syntax tree node associated with production
					// catch-clauses: specific-catch-clauses

					s += m_specific_catch_clauses.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_catch_clauses_2:
					// emit syntax tree node associated with production
					// catch-clauses: specific-catch-clauses-optional general-catch-clause

					s += m_specific_catch_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_general_catch_clause.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule catch-clauses

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule catch-clauses with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			catch_clauses.production_kind kind = (catch_clauses.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case catch_clauses.production_kind.g_catch_clauses_1:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses

						m_specific_catch_clauses.Visit (visitor, appData);
				break;
				case catch_clauses.production_kind.g_catch_clauses_2:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses-optional general-catch-clause

						m_specific_catch_clauses_optional.Visit (visitor, appData);
						m_general_catch_clause.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_specific_catch_clauses?.reparent (this);
			m_specific_catch_clauses_optional?.reparent (this);
			m_general_catch_clause?.reparent (this);
		}

		//
		// initialize object associated with syntax rule catch-clauses
		//

		public void _init ()
		{
			m_specific_catch_clauses = null;
			m_specific_catch_clauses_optional = null;
			m_general_catch_clause = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule catch-clauses

		// counter of all nodes associated with syntax rule catch-clauses
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule catch-clauses
		[DataMember (Name = "m_specific_catch_clauses")] public specific_catch_clauses m_specific_catch_clauses { get; private set; }
		[DataMember (Name = "m_specific_catch_clauses_optional")] public specific_catch_clauses_optional m_specific_catch_clauses_optional { get; private set; }
		[DataMember (Name = "m_general_catch_clause")] public general_catch_clause m_general_catch_clause { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule catch-clauses

		// delegate function (callback) prototype associated with syntax rule catch-clauses
		public delegate bool catch_clauses_Callback (SyntaxTreeCallbackReason reason, catch_clauses.production_kind kind, catch_clauses p_catch_clauses);

		// event associated with syntax rule catch-clauses
		public event catch_clauses_Callback catch_clauses_Event;

		// event trigger associated with syntax rule catch-clauses
		public bool Raise_catch_clauses_Event (SyntaxTreeCallbackReason reason, catch_clauses.production_kind kind, catch_clauses p_catch_clauses)
		{
			bool? status = catch_clauses_Event?.Invoke (reason, kind, p_catch_clauses);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule catch-clauses
		//
		// traverse syntax tree node associated with any production of syntax rule catch-clauses
		//

		public void Traverse (catch_clauses p_catch_clauses)
		{
			if (p_catch_clauses.isLocked())
				return;
			p_catch_clauses.dolock();
			catch_clauses.production_kind kind = (catch_clauses.production_kind) p_catch_clauses.kind;
			p_catch_clauses.turn_reset ();
			if (Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_catch_clauses))
			switch (kind)
			{
				case catch_clauses.production_kind.g_catch_clauses_1:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses

					if (Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_catch_clauses))
						Traverse (p_catch_clauses.m_specific_catch_clauses);
					p_catch_clauses.turn_inc ();
					Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_catch_clauses);
				break;
				case catch_clauses.production_kind.g_catch_clauses_2:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses-optional general-catch-clause

					if (Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_catch_clauses))
						Traverse (p_catch_clauses.m_specific_catch_clauses_optional);
					p_catch_clauses.turn_inc ();
					if (Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_catch_clauses))
						Traverse (p_catch_clauses.m_general_catch_clause);
					p_catch_clauses.turn_inc ();
					Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_catch_clauses);
				break;
			}
			Raise_catch_clauses_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_catch_clauses);
			p_catch_clauses.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule catch-clauses
		//

		public void TraverseCommon (catch_clauses p_catch_clauses)
		{
			catch_clauses.production_kind kind = (catch_clauses.production_kind) p_catch_clauses.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_catch_clauses))
			switch (kind)
			{
				case catch_clauses.production_kind.g_catch_clauses_1:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses

						TraverseCommon (p_catch_clauses.m_specific_catch_clauses);
				break;
				case catch_clauses.production_kind.g_catch_clauses_2:
					// traverse syntax tree node associated with production
					// catch-clauses: specific-catch-clauses-optional general-catch-clause

						TraverseCommon (p_catch_clauses.m_specific_catch_clauses_optional);
						TraverseCommon (p_catch_clauses.m_general_catch_clause);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_catch_clauses);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule catch-clauses

		//
		// create syntax tree node associated with production
		// catch-clauses: specific-catch-clauses

		//

		public catch_clauses catch_clauses_1 (specific_catch_clauses p_specific_catch_clauses)
		{
			catch_clauses p_catch_clauses_ref = new catch_clauses(p_specific_catch_clauses);
			p_specific_catch_clauses.parent = p_catch_clauses_ref;
			Raise_catch_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, catch_clauses.production_kind.g_catch_clauses_1, p_catch_clauses_ref);
			return p_catch_clauses_ref;
		}

		//
		// create syntax tree node associated with production
		// catch-clauses: specific-catch-clauses-optional general-catch-clause

		//

		public catch_clauses catch_clauses_2 (specific_catch_clauses_optional p_specific_catch_clauses_optional, general_catch_clause p_general_catch_clause)
		{
			catch_clauses p_catch_clauses_ref = new catch_clauses(p_specific_catch_clauses_optional, p_general_catch_clause);
			p_specific_catch_clauses_optional.parent = p_catch_clauses_ref;
			p_general_catch_clause.parent = p_catch_clauses_ref;
			Raise_catch_clauses_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, catch_clauses.production_kind.g_catch_clauses_2, p_catch_clauses_ref);
			return p_catch_clauses_ref;
		}
		#endregion
	};
}
