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
	// class associated with syntax rule rank-specifier
	//

	[DataContract]
	public class	rank_specifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule rank-specifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule rank-specifier
		{
			g_rank_specifier_1 = 1,	// '[' dim-separators-optional ']'

		};
		#endregion
		#region production markers associated with the syntax rule rank-specifier

		// markers associated with production: rank-specifier -> '[' dim-separators-optional ']'

		public enum production_marker_1 : ushort
		{
			m_dim_separators_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule rank-specifier

		// Constructor declaration(s) associated with production(s) of syntax rule rank-specifier

		//
		// Constructor associated with the following production(s)
		// rank-specifier -> '[' dim-separators-optional ']'

		//

		public rank_specifier (SyntaxTreeToken p_token, dim_separators_optional p_dim_separators_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._rank_specifier_ID, (uint) production_kind.g_rank_specifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lab = p_token;
			children[1] = m_dim_separators_optional = p_dim_separators_optional;
			children[2] = m_rab = p_token_1;
		}

		public rank_specifier () { }

		// Copy constructor

		public rank_specifier (rank_specifier p_rank_specifier) : base (p_rank_specifier.id, p_rank_specifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_rank_specifier.appInfo;
			switch ((production_kind) p_rank_specifier.kind)
			{
				case production_kind.g_rank_specifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lab = (p_rank_specifier.m_lab != null) ? new SyntaxTreeToken (p_rank_specifier.m_lab) : null) != null) m_lab.parent = this;
					if ((children [1] = m_dim_separators_optional = (p_rank_specifier.m_dim_separators_optional != null) ? new dim_separators_optional (p_rank_specifier.m_dim_separators_optional) : null) != null) m_dim_separators_optional.parent = this;
					if ((children [2] = m_rab = (p_rank_specifier.m_rab != null) ? new SyntaxTreeToken (p_rank_specifier.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "rank_specifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new rank_specifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lab?.Dispose ();
			m_dim_separators_optional?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule rank-specifier

		// Content changing function(s) associated with production(s) of syntax rule rank-specifier

		//
		// Content changing function associated with following production(s)
		// rank-specifier -> '[' dim-separators-optional ']'

		//

		public void change(SyntaxTreeToken p_token, dim_separators_optional p_dim_separators_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_rank_specifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lab = p_token;
			children [1] = m_dim_separators_optional = p_dim_separators_optional;
			children [2] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule rank-specifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_dim_separators_optional != null) && m_dim_separators_optional.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule rank-specifier

		//
		// emit production tree node associated with any production of syntax rule rank-specifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_rank_specifier_1:
					// emit syntax tree node associated with production
					// rank-specifier: '[' dim-separators-optional ']'

					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_dim_separators_optional.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule rank-specifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "rank_specifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_rank_specifier_1:
					// emit syntax tree node associated with production
					// rank-specifier: '[' dim-separators-optional ']'

					s += "lab";
					s += ' ';
					s += m_dim_separators_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule rank-specifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			rank_specifier.production_kind kind = (rank_specifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case rank_specifier.production_kind.g_rank_specifier_1:
					// traverse syntax tree node associated with production
					// rank-specifier: '[' dim-separators-optional ']'

						m_lab.Visit (visitor, appData);
						m_dim_separators_optional.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lab?.reparent (this);
			m_dim_separators_optional?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule rank-specifier
		//

		public void _init ()
		{
			m_lab = null;
			m_dim_separators_optional = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule rank-specifier

		// counter of all nodes associated with syntax rule rank-specifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule rank-specifier
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_dim_separators_optional")] public dim_separators_optional m_dim_separators_optional { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule rank-specifier

		// delegate function (callback) prototype associated with syntax rule rank-specifier
		public delegate bool rank_specifier_Callback (SyntaxTreeCallbackReason reason, rank_specifier.production_kind kind, rank_specifier p_rank_specifier);

		// event associated with syntax rule rank-specifier
		public event rank_specifier_Callback rank_specifier_Event;

		// event trigger associated with syntax rule rank-specifier
		public bool Raise_rank_specifier_Event (SyntaxTreeCallbackReason reason, rank_specifier.production_kind kind, rank_specifier p_rank_specifier)
		{
			bool? status = rank_specifier_Event?.Invoke (reason, kind, p_rank_specifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule rank-specifier
		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifier
		//

		public void Traverse (rank_specifier p_rank_specifier)
		{
			if (p_rank_specifier.isLocked())
				return;
			p_rank_specifier.dolock();
			rank_specifier.production_kind kind = (rank_specifier.production_kind) p_rank_specifier.kind;
			p_rank_specifier.turn_reset ();
			if (Raise_rank_specifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_rank_specifier))
			switch (kind)
			{
				case rank_specifier.production_kind.g_rank_specifier_1:
					// traverse syntax tree node associated with production
					// rank-specifier: '[' dim-separators-optional ']'

					if (Raise_rank_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_rank_specifier))
						Traverse (p_rank_specifier.m_dim_separators_optional);
					p_rank_specifier.turn_inc ();
					Raise_rank_specifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_rank_specifier);
				break;
			}
			Raise_rank_specifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_rank_specifier);
			p_rank_specifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule rank-specifier
		//

		public void TraverseCommon (rank_specifier p_rank_specifier)
		{
			rank_specifier.production_kind kind = (rank_specifier.production_kind) p_rank_specifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_rank_specifier))
			switch (kind)
			{
				case rank_specifier.production_kind.g_rank_specifier_1:
					// traverse syntax tree node associated with production
					// rank-specifier: '[' dim-separators-optional ']'

						TraverseCommon (p_rank_specifier.m_lab);
						TraverseCommon (p_rank_specifier.m_dim_separators_optional);
						TraverseCommon (p_rank_specifier.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_rank_specifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule rank-specifier

		//
		// create syntax tree node associated with production
		// rank-specifier: '[' dim-separators-optional ']'

		//

		public rank_specifier rank_specifier_1 (SyntaxTreeToken p_token, dim_separators_optional p_dim_separators_optional, SyntaxTreeToken p_token_1)
		{
			rank_specifier p_rank_specifier_ref = new rank_specifier(p_token, p_dim_separators_optional, p_token_1);
			p_token.parent = p_rank_specifier_ref;
			p_dim_separators_optional.parent = p_rank_specifier_ref;
			p_token_1.parent = p_rank_specifier_ref;
			Raise_rank_specifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, rank_specifier.production_kind.g_rank_specifier_1, p_rank_specifier_ref);
			return p_rank_specifier_ref;
		}
		#endregion
	};
}
