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
	// class associated with syntax rule general-catch-clause
	//

	[DataContract]
	public class	general_catch_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule general-catch-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule general-catch-clause
		{
			g_general_catch_clause_1 = 1,	// catch block

		};
		#endregion
		#region production markers associated with the syntax rule general-catch-clause

		// markers associated with production: general-catch-clause -> catch block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule general-catch-clause

		// Constructor declaration(s) associated with production(s) of syntax rule general-catch-clause

		//
		// Constructor associated with the following production(s)
		// general-catch-clause -> catch block

		//

		public general_catch_clause (SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._general_catch_clause_ID, (uint) production_kind.g_general_catch_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_catch = p_token;
			children[1] = m_block = p_block;
		}

		public general_catch_clause () { }

		// Copy constructor

		public general_catch_clause (general_catch_clause p_general_catch_clause) : base (p_general_catch_clause.id, p_general_catch_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_general_catch_clause.appInfo;
			switch ((production_kind) p_general_catch_clause.kind)
			{
				case production_kind.g_general_catch_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_catch = (p_general_catch_clause.m_catch != null) ? new SyntaxTreeToken (p_general_catch_clause.m_catch) : null) != null) m_catch.parent = this;
					if ((children [1] = m_block = (p_general_catch_clause.m_block != null) ? new block (p_general_catch_clause.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "general_catch_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new general_catch_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_catch?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule general-catch-clause

		// Content changing function(s) associated with production(s) of syntax rule general-catch-clause

		//
		// Content changing function associated with following production(s)
		// general-catch-clause -> catch block

		//

		public void change(SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_general_catch_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_catch = p_token;
			children [1] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule general-catch-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_catch != null) && m_catch.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule general-catch-clause

		//
		// emit production tree node associated with any production of syntax rule general-catch-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_general_catch_clause_1:
					// emit syntax tree node associated with production
					// general-catch-clause: catch block

					s += m_catch.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule general-catch-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "general_catch_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_general_catch_clause_1:
					// emit syntax tree node associated with production
					// general-catch-clause: catch block

					s += "catch";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule general-catch-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule general-catch-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			general_catch_clause.production_kind kind = (general_catch_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case general_catch_clause.production_kind.g_general_catch_clause_1:
					// traverse syntax tree node associated with production
					// general-catch-clause: catch block

						m_catch.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_catch?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule general-catch-clause
		//

		public void _init ()
		{
			m_catch = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule general-catch-clause

		// counter of all nodes associated with syntax rule general-catch-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule general-catch-clause
		[DataMember (Name = "m_catch")] public SyntaxTreeToken m_catch { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule general-catch-clause

		// delegate function (callback) prototype associated with syntax rule general-catch-clause
		public delegate bool general_catch_clause_Callback (SyntaxTreeCallbackReason reason, general_catch_clause.production_kind kind, general_catch_clause p_general_catch_clause);

		// event associated with syntax rule general-catch-clause
		public event general_catch_clause_Callback general_catch_clause_Event;

		// event trigger associated with syntax rule general-catch-clause
		public bool Raise_general_catch_clause_Event (SyntaxTreeCallbackReason reason, general_catch_clause.production_kind kind, general_catch_clause p_general_catch_clause)
		{
			bool? status = general_catch_clause_Event?.Invoke (reason, kind, p_general_catch_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule general-catch-clause
		//
		// traverse syntax tree node associated with any production of syntax rule general-catch-clause
		//

		public void Traverse (general_catch_clause p_general_catch_clause)
		{
			if (p_general_catch_clause.isLocked())
				return;
			p_general_catch_clause.dolock();
			general_catch_clause.production_kind kind = (general_catch_clause.production_kind) p_general_catch_clause.kind;
			p_general_catch_clause.turn_reset ();
			if (Raise_general_catch_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_general_catch_clause))
			switch (kind)
			{
				case general_catch_clause.production_kind.g_general_catch_clause_1:
					// traverse syntax tree node associated with production
					// general-catch-clause: catch block

					if (Raise_general_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_general_catch_clause))
						Traverse (p_general_catch_clause.m_block);
					p_general_catch_clause.turn_inc ();
					Raise_general_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_general_catch_clause);
				break;
			}
			Raise_general_catch_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_general_catch_clause);
			p_general_catch_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule general-catch-clause
		//

		public void TraverseCommon (general_catch_clause p_general_catch_clause)
		{
			general_catch_clause.production_kind kind = (general_catch_clause.production_kind) p_general_catch_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_general_catch_clause))
			switch (kind)
			{
				case general_catch_clause.production_kind.g_general_catch_clause_1:
					// traverse syntax tree node associated with production
					// general-catch-clause: catch block

						TraverseCommon (p_general_catch_clause.m_catch);
						TraverseCommon (p_general_catch_clause.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_general_catch_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule general-catch-clause

		//
		// create syntax tree node associated with production
		// general-catch-clause: catch block

		//

		public general_catch_clause general_catch_clause_1 (SyntaxTreeToken p_token, block p_block)
		{
			general_catch_clause p_general_catch_clause_ref = new general_catch_clause(p_token, p_block);
			p_token.parent = p_general_catch_clause_ref;
			p_block.parent = p_general_catch_clause_ref;
			Raise_general_catch_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, general_catch_clause.production_kind.g_general_catch_clause_1, p_general_catch_clause_ref);
			return p_general_catch_clause_ref;
		}
		#endregion
	};
}
