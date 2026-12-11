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
	// class associated with syntax rule array-type
	//

	[DataContract]
	public class	array_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule array-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule array-type
		{
			g_array_type_1 = 1,	// non-array-type rank-specifiers

		};
		#endregion
		#region production markers associated with the syntax rule array-type

		// markers associated with production: array-type -> non-array-type rank-specifiers

		public enum production_marker_1 : ushort
		{
			m_non_array_type,
			m_rank_specifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule array-type

		// Constructor declaration(s) associated with production(s) of syntax rule array-type

		//
		// Constructor associated with the following production(s)
		// array-type -> non-array-type rank-specifiers

		//

		public array_type (non_array_type p_non_array_type, rank_specifiers p_rank_specifiers) : base ((uint) ProductionID._array_type_ID, (uint) production_kind.g_array_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_non_array_type = p_non_array_type;
			children[1] = m_rank_specifiers = p_rank_specifiers;
		}

		public array_type () { }

		// Copy constructor

		public array_type (array_type p_array_type) : base (p_array_type.id, p_array_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_array_type.appInfo;
			switch ((production_kind) p_array_type.kind)
			{
				case production_kind.g_array_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_non_array_type = (p_array_type.m_non_array_type != null) ? new non_array_type (p_array_type.m_non_array_type) : null) != null) m_non_array_type.parent = this;
					if ((children [1] = m_rank_specifiers = (p_array_type.m_rank_specifiers != null) ? new rank_specifiers (p_array_type.m_rank_specifiers) : null) != null) m_rank_specifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "array_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new array_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_non_array_type?.Dispose ();
			m_rank_specifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule array-type

		// Content changing function(s) associated with production(s) of syntax rule array-type

		//
		// Content changing function associated with following production(s)
		// array-type -> non-array-type rank-specifiers

		//

		public void change(non_array_type p_non_array_type, rank_specifiers p_rank_specifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_non_array_type = p_non_array_type;
			children [1] = m_rank_specifiers = p_rank_specifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule array-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_non_array_type != null) && m_non_array_type.checkInclusion (element) ||
				(m_rank_specifiers != null) && m_rank_specifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule array-type

		//
		// emit production tree node associated with any production of syntax rule array-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_array_type_1:
					// emit syntax tree node associated with production
					// array-type: non-array-type rank-specifiers

					s += m_non_array_type.Emit (depth - 1);
					s += " ";
					s += m_rank_specifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule array-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "array_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_array_type_1:
					// emit syntax tree node associated with production
					// array-type: non-array-type rank-specifiers

					s += m_non_array_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_rank_specifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule array-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule array-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			array_type.production_kind kind = (array_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case array_type.production_kind.g_array_type_1:
					// traverse syntax tree node associated with production
					// array-type: non-array-type rank-specifiers

						m_non_array_type.Visit (visitor, appData);
						m_rank_specifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_non_array_type?.reparent (this);
			m_rank_specifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule array-type
		//

		public void _init ()
		{
			m_non_array_type = null;
			m_rank_specifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule array-type

		// counter of all nodes associated with syntax rule array-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule array-type
		[DataMember (Name = "m_non_array_type")] public non_array_type m_non_array_type { get; private set; }
		[DataMember (Name = "m_rank_specifiers")] public rank_specifiers m_rank_specifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule array-type

		// delegate function (callback) prototype associated with syntax rule array-type
		public delegate bool array_type_Callback (SyntaxTreeCallbackReason reason, array_type.production_kind kind, array_type p_array_type);

		// event associated with syntax rule array-type
		public event array_type_Callback array_type_Event;

		// event trigger associated with syntax rule array-type
		public bool Raise_array_type_Event (SyntaxTreeCallbackReason reason, array_type.production_kind kind, array_type p_array_type)
		{
			bool? status = array_type_Event?.Invoke (reason, kind, p_array_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule array-type
		//
		// traverse syntax tree node associated with any production of syntax rule array-type
		//

		public void Traverse (array_type p_array_type)
		{
			if (p_array_type.isLocked())
				return;
			p_array_type.dolock();
			array_type.production_kind kind = (array_type.production_kind) p_array_type.kind;
			p_array_type.turn_reset ();
			if (Raise_array_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_array_type))
			switch (kind)
			{
				case array_type.production_kind.g_array_type_1:
					// traverse syntax tree node associated with production
					// array-type: non-array-type rank-specifiers

					if (Raise_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_type))
						Traverse (p_array_type.m_non_array_type);
					p_array_type.turn_inc ();
					if (Raise_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_type))
						Traverse (p_array_type.m_rank_specifiers);
					p_array_type.turn_inc ();
					Raise_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_type);
				break;
			}
			Raise_array_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_array_type);
			p_array_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule array-type
		//

		public void TraverseCommon (array_type p_array_type)
		{
			array_type.production_kind kind = (array_type.production_kind) p_array_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_array_type))
			switch (kind)
			{
				case array_type.production_kind.g_array_type_1:
					// traverse syntax tree node associated with production
					// array-type: non-array-type rank-specifiers

						TraverseCommon (p_array_type.m_non_array_type);
						TraverseCommon (p_array_type.m_rank_specifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_array_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule array-type

		//
		// create syntax tree node associated with production
		// array-type: non-array-type rank-specifiers

		//

		public array_type array_type_1 (non_array_type p_non_array_type, rank_specifiers p_rank_specifiers)
		{
			array_type p_array_type_ref = new array_type(p_non_array_type, p_rank_specifiers);
			p_non_array_type.parent = p_array_type_ref;
			p_rank_specifiers.parent = p_array_type_ref;
			Raise_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_type.production_kind.g_array_type_1, p_array_type_ref);
			return p_array_type_ref;
		}
		#endregion
	};
}
