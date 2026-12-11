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
	// class associated with syntax rule specific-catch-clause
	//

	[DataContract]
	public class	specific_catch_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule specific-catch-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule specific-catch-clause
		{
			g_specific_catch_clause_1 = 1,	// catch exception-specifier exception-filter-optional block

			g_specific_catch_clause_2 = 2,	// catch exception-filter block

		};
		#endregion
		#region production markers associated with the syntax rule specific-catch-clause

		// markers associated with production: specific-catch-clause -> catch exception-specifier exception-filter-optional block

		public enum production_marker_1 : ushort
		{
			m_exception_specifier,
			m_exception_filter_optional,
			m_block,
			final
		};

		// markers associated with production: specific-catch-clause -> catch exception-filter block

		public enum production_marker_2 : ushort
		{
			m_exception_filter,
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule specific-catch-clause

		// Constructor declaration(s) associated with production(s) of syntax rule specific-catch-clause

		//
		// Constructor associated with the following production(s)
		// specific-catch-clause -> catch exception-specifier exception-filter-optional block

		//

		public specific_catch_clause (SyntaxTreeToken p_token, exception_specifier p_exception_specifier, exception_filter_optional p_exception_filter_optional, block p_block) : base ((uint) ProductionID._specific_catch_clause_ID, (uint) production_kind.g_specific_catch_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_catch = p_token;
			children[1] = m_exception_specifier = p_exception_specifier;
			children[2] = m_exception_filter_optional = p_exception_filter_optional;
			children[3] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// specific-catch-clause -> catch exception-filter block

		//

		public specific_catch_clause (SyntaxTreeToken p_token, exception_filter p_exception_filter, block p_block) : base ((uint) ProductionID._specific_catch_clause_ID, (uint) production_kind.g_specific_catch_clause_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_catch = p_token;
			children[1] = m_exception_filter = p_exception_filter;
			children[2] = m_block = p_block;
		}

		public specific_catch_clause () { }

		// Copy constructor

		public specific_catch_clause (specific_catch_clause p_specific_catch_clause) : base (p_specific_catch_clause.id, p_specific_catch_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_specific_catch_clause.appInfo;
			switch ((production_kind) p_specific_catch_clause.kind)
			{
				case production_kind.g_specific_catch_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_catch = (p_specific_catch_clause.m_catch != null) ? new SyntaxTreeToken (p_specific_catch_clause.m_catch) : null) != null) m_catch.parent = this;
					if ((children [1] = m_exception_specifier = (p_specific_catch_clause.m_exception_specifier != null) ? new exception_specifier (p_specific_catch_clause.m_exception_specifier) : null) != null) m_exception_specifier.parent = this;
					if ((children [2] = m_exception_filter_optional = (p_specific_catch_clause.m_exception_filter_optional != null) ? new exception_filter_optional (p_specific_catch_clause.m_exception_filter_optional) : null) != null) m_exception_filter_optional.parent = this;
					if ((children [3] = m_block = (p_specific_catch_clause.m_block != null) ? new block (p_specific_catch_clause.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_specific_catch_clause_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_catch = (p_specific_catch_clause.m_catch != null) ? new SyntaxTreeToken (p_specific_catch_clause.m_catch) : null) != null) m_catch.parent = this;
					if ((children [1] = m_exception_filter = (p_specific_catch_clause.m_exception_filter != null) ? new exception_filter (p_specific_catch_clause.m_exception_filter) : null) != null) m_exception_filter.parent = this;
					if ((children [2] = m_block = (p_specific_catch_clause.m_block != null) ? new block (p_specific_catch_clause.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "specific_catch_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new specific_catch_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_catch?.Dispose ();
			m_exception_specifier?.Dispose ();
			m_exception_filter_optional?.Dispose ();
			m_block?.Dispose ();
			m_exception_filter?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule specific-catch-clause

		// Content changing function(s) associated with production(s) of syntax rule specific-catch-clause

		//
		// Content changing function associated with following production(s)
		// specific-catch-clause -> catch exception-specifier exception-filter-optional block

		//

		public void change(SyntaxTreeToken p_token, exception_specifier p_exception_specifier, exception_filter_optional p_exception_filter_optional, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_catch = p_token;
			children [1] = m_exception_specifier = p_exception_specifier;
			children [2] = m_exception_filter_optional = p_exception_filter_optional;
			children [3] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// specific-catch-clause -> catch exception-filter block

		//

		public void change(SyntaxTreeToken p_token, exception_filter p_exception_filter, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_specific_catch_clause_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_catch = p_token;
			children [1] = m_exception_filter = p_exception_filter;
			children [2] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule specific-catch-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_catch != null) && m_catch.checkInclusion (element) ||
				(m_exception_specifier != null) && m_exception_specifier.checkInclusion (element) ||
				(m_exception_filter_optional != null) && m_exception_filter_optional.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_exception_filter != null) && m_exception_filter.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule specific-catch-clause

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_specific_catch_clause_1:
					// emit syntax tree node associated with production
					// specific-catch-clause: catch exception-specifier exception-filter-optional block

					s += m_catch.Emit (depth - 1);
					s += " ";
					s += m_exception_specifier.Emit (depth - 1);
					s += " ";
					s += m_exception_filter_optional.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_specific_catch_clause_2:
					// emit syntax tree node associated with production
					// specific-catch-clause: catch exception-filter block

					s += m_catch.Emit (depth - 1);
					s += " ";
					s += m_exception_filter.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule specific-catch-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "specific_catch_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_specific_catch_clause_1:
					// emit syntax tree node associated with production
					// specific-catch-clause: catch exception-specifier exception-filter-optional block

					s += "catch";
					s += ' ';
					s += m_exception_specifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_exception_filter_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_specific_catch_clause_2:
					// emit syntax tree node associated with production
					// specific-catch-clause: catch exception-filter block

					s += "catch";
					s += ' ';
					s += m_exception_filter.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule specific-catch-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			specific_catch_clause.production_kind kind = (specific_catch_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case specific_catch_clause.production_kind.g_specific_catch_clause_1:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-specifier exception-filter-optional block

						m_catch.Visit (visitor, appData);
						m_exception_specifier.Visit (visitor, appData);
						m_exception_filter_optional.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
				case specific_catch_clause.production_kind.g_specific_catch_clause_2:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-filter block

						m_catch.Visit (visitor, appData);
						m_exception_filter.Visit (visitor, appData);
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
			m_exception_specifier?.reparent (this);
			m_exception_filter_optional?.reparent (this);
			m_block?.reparent (this);
			m_exception_filter?.reparent (this);
		}

		//
		// initialize object associated with syntax rule specific-catch-clause
		//

		public void _init ()
		{
			m_catch = null;
			m_exception_specifier = null;
			m_exception_filter_optional = null;
			m_block = null;
			m_exception_filter = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule specific-catch-clause

		// counter of all nodes associated with syntax rule specific-catch-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule specific-catch-clause
		[DataMember (Name = "m_catch")] public SyntaxTreeToken m_catch { get; private set; }
		[DataMember (Name = "m_exception_specifier")] public exception_specifier m_exception_specifier { get; private set; }
		[DataMember (Name = "m_exception_filter_optional")] public exception_filter_optional m_exception_filter_optional { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_exception_filter")] public exception_filter m_exception_filter { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule specific-catch-clause

		// delegate function (callback) prototype associated with syntax rule specific-catch-clause
		public delegate bool specific_catch_clause_Callback (SyntaxTreeCallbackReason reason, specific_catch_clause.production_kind kind, specific_catch_clause p_specific_catch_clause);

		// event associated with syntax rule specific-catch-clause
		public event specific_catch_clause_Callback specific_catch_clause_Event;

		// event trigger associated with syntax rule specific-catch-clause
		public bool Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason reason, specific_catch_clause.production_kind kind, specific_catch_clause p_specific_catch_clause)
		{
			bool? status = specific_catch_clause_Event?.Invoke (reason, kind, p_specific_catch_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule specific-catch-clause
		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clause
		//

		public void Traverse (specific_catch_clause p_specific_catch_clause)
		{
			if (p_specific_catch_clause.isLocked())
				return;
			p_specific_catch_clause.dolock();
			specific_catch_clause.production_kind kind = (specific_catch_clause.production_kind) p_specific_catch_clause.kind;
			p_specific_catch_clause.turn_reset ();
			if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_specific_catch_clause))
			switch (kind)
			{
				case specific_catch_clause.production_kind.g_specific_catch_clause_1:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-specifier exception-filter-optional block

					if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause))
						Traverse (p_specific_catch_clause.m_exception_specifier);
					p_specific_catch_clause.turn_inc ();
					if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause))
						Traverse (p_specific_catch_clause.m_exception_filter_optional);
					p_specific_catch_clause.turn_inc ();
					if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause))
						Traverse (p_specific_catch_clause.m_block);
					p_specific_catch_clause.turn_inc ();
					Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause);
				break;
				case specific_catch_clause.production_kind.g_specific_catch_clause_2:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-filter block

					if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause))
						Traverse (p_specific_catch_clause.m_exception_filter);
					p_specific_catch_clause.turn_inc ();
					if (Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause))
						Traverse (p_specific_catch_clause.m_block);
					p_specific_catch_clause.turn_inc ();
					Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_specific_catch_clause);
				break;
			}
			Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_specific_catch_clause);
			p_specific_catch_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule specific-catch-clause
		//

		public void TraverseCommon (specific_catch_clause p_specific_catch_clause)
		{
			specific_catch_clause.production_kind kind = (specific_catch_clause.production_kind) p_specific_catch_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_specific_catch_clause))
			switch (kind)
			{
				case specific_catch_clause.production_kind.g_specific_catch_clause_1:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-specifier exception-filter-optional block

						TraverseCommon (p_specific_catch_clause.m_catch);
						TraverseCommon (p_specific_catch_clause.m_exception_specifier);
						TraverseCommon (p_specific_catch_clause.m_exception_filter_optional);
						TraverseCommon (p_specific_catch_clause.m_block);
				break;
				case specific_catch_clause.production_kind.g_specific_catch_clause_2:
					// traverse syntax tree node associated with production
					// specific-catch-clause: catch exception-filter block

						TraverseCommon (p_specific_catch_clause.m_catch);
						TraverseCommon (p_specific_catch_clause.m_exception_filter);
						TraverseCommon (p_specific_catch_clause.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_specific_catch_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule specific-catch-clause

		//
		// create syntax tree node associated with production
		// specific-catch-clause: catch exception-specifier exception-filter-optional block

		//

		public specific_catch_clause specific_catch_clause_1 (SyntaxTreeToken p_token, exception_specifier p_exception_specifier, exception_filter_optional p_exception_filter_optional, block p_block)
		{
			specific_catch_clause p_specific_catch_clause_ref = new specific_catch_clause(p_token, p_exception_specifier, p_exception_filter_optional, p_block);
			p_token.parent = p_specific_catch_clause_ref;
			p_exception_specifier.parent = p_specific_catch_clause_ref;
			p_exception_filter_optional.parent = p_specific_catch_clause_ref;
			p_block.parent = p_specific_catch_clause_ref;
			Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clause.production_kind.g_specific_catch_clause_1, p_specific_catch_clause_ref);
			return p_specific_catch_clause_ref;
		}

		//
		// create syntax tree node associated with production
		// specific-catch-clause: catch exception-filter block

		//

		public specific_catch_clause specific_catch_clause_2 (SyntaxTreeToken p_token, exception_filter p_exception_filter, block p_block)
		{
			specific_catch_clause p_specific_catch_clause_ref = new specific_catch_clause(p_token, p_exception_filter, p_block);
			p_token.parent = p_specific_catch_clause_ref;
			p_exception_filter.parent = p_specific_catch_clause_ref;
			p_block.parent = p_specific_catch_clause_ref;
			Raise_specific_catch_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, specific_catch_clause.production_kind.g_specific_catch_clause_2, p_specific_catch_clause_ref);
			return p_specific_catch_clause_ref;
		}
		#endregion
	};
}
