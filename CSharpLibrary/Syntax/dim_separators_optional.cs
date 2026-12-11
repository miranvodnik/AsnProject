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
	// class associated with syntax rule dim-separators-optional
	//

	[DataContract]
	public class	dim_separators_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule dim-separators-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule dim-separators-optional
		{
			g_dim_separators_optional_1 = 1,	// %empty

			g_dim_separators_optional_2 = 2,	// dim-separators

		};
		#endregion
		#region production markers associated with the syntax rule dim-separators-optional

		// markers associated with production: dim-separators-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: dim-separators-optional -> dim-separators

		public enum production_marker_2 : ushort
		{
			m_dim_separators,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule dim-separators-optional

		// Constructor declaration(s) associated with production(s) of syntax rule dim-separators-optional

		//
		// Constructor associated with the following production(s)
		// dim-separators-optional -> %empty

		//

		public dim_separators_optional () : base ((uint) ProductionID._dim_separators_optional_ID, (uint) production_kind.g_dim_separators_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// dim-separators-optional -> dim-separators

		//

		public dim_separators_optional (dim_separators p_dim_separators) : base ((uint) ProductionID._dim_separators_optional_ID, (uint) production_kind.g_dim_separators_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_dim_separators = p_dim_separators;
		}

		// Copy constructor

		public dim_separators_optional (dim_separators_optional p_dim_separators_optional) : base (p_dim_separators_optional.id, p_dim_separators_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_dim_separators_optional.appInfo;
			switch ((production_kind) p_dim_separators_optional.kind)
			{
				case production_kind.g_dim_separators_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_dim_separators_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_dim_separators = (p_dim_separators_optional.m_dim_separators != null) ? new dim_separators (p_dim_separators_optional.m_dim_separators) : null) != null) m_dim_separators.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "dim_separators_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new dim_separators_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_dim_separators?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule dim-separators-optional

		// Content changing function(s) associated with production(s) of syntax rule dim-separators-optional

		//
		// Content changing function associated with following production(s)
		// dim-separators-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_dim_separators_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// dim-separators-optional -> dim-separators

		//

		public void change(dim_separators p_dim_separators)
		{
			_init ();
			this.kind = (uint) production_kind.g_dim_separators_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_dim_separators = p_dim_separators;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule dim-separators-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_dim_separators != null) && m_dim_separators.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule dim-separators-optional

		//
		// emit production tree node associated with any production of syntax rule dim-separators-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_dim_separators_optional_1:
					// emit syntax tree node associated with production
					// dim-separators-optional: %empty

				break;
				case production_kind.g_dim_separators_optional_2:
					// emit syntax tree node associated with production
					// dim-separators-optional: dim-separators

					s += m_dim_separators.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule dim-separators-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "dim_separators_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_dim_separators_optional_1:
					// emit syntax tree node associated with production
					// dim-separators-optional: %empty

				break;
				case production_kind.g_dim_separators_optional_2:
					// emit syntax tree node associated with production
					// dim-separators-optional: dim-separators

					s += m_dim_separators.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule dim-separators-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			dim_separators_optional.production_kind kind = (dim_separators_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case dim_separators_optional.production_kind.g_dim_separators_optional_1:
					// traverse syntax tree node associated with production
					// dim-separators-optional: %empty

				break;
				case dim_separators_optional.production_kind.g_dim_separators_optional_2:
					// traverse syntax tree node associated with production
					// dim-separators-optional: dim-separators

						m_dim_separators.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_dim_separators?.reparent (this);
		}

		//
		// initialize object associated with syntax rule dim-separators-optional
		//

		public void _init ()
		{
			m_dim_separators = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule dim-separators-optional

		// counter of all nodes associated with syntax rule dim-separators-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule dim-separators-optional
		[DataMember (Name = "m_dim_separators")] public dim_separators m_dim_separators { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule dim-separators-optional

		// delegate function (callback) prototype associated with syntax rule dim-separators-optional
		public delegate bool dim_separators_optional_Callback (SyntaxTreeCallbackReason reason, dim_separators_optional.production_kind kind, dim_separators_optional p_dim_separators_optional);

		// event associated with syntax rule dim-separators-optional
		public event dim_separators_optional_Callback dim_separators_optional_Event;

		// event trigger associated with syntax rule dim-separators-optional
		public bool Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason reason, dim_separators_optional.production_kind kind, dim_separators_optional p_dim_separators_optional)
		{
			bool? status = dim_separators_optional_Event?.Invoke (reason, kind, p_dim_separators_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule dim-separators-optional
		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators-optional
		//

		public void Traverse (dim_separators_optional p_dim_separators_optional)
		{
			if (p_dim_separators_optional.isLocked())
				return;
			p_dim_separators_optional.dolock();
			dim_separators_optional.production_kind kind = (dim_separators_optional.production_kind) p_dim_separators_optional.kind;
			p_dim_separators_optional.turn_reset ();
			if (Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_dim_separators_optional))
			switch (kind)
			{
				case dim_separators_optional.production_kind.g_dim_separators_optional_1:
					// traverse syntax tree node associated with production
					// dim-separators-optional: %empty

				break;
				case dim_separators_optional.production_kind.g_dim_separators_optional_2:
					// traverse syntax tree node associated with production
					// dim-separators-optional: dim-separators

					if (Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dim_separators_optional))
						Traverse (p_dim_separators_optional.m_dim_separators);
					p_dim_separators_optional.turn_inc ();
					Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dim_separators_optional);
				break;
			}
			Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_dim_separators_optional);
			p_dim_separators_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule dim-separators-optional
		//

		public void TraverseCommon (dim_separators_optional p_dim_separators_optional)
		{
			dim_separators_optional.production_kind kind = (dim_separators_optional.production_kind) p_dim_separators_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_dim_separators_optional))
			switch (kind)
			{
				case dim_separators_optional.production_kind.g_dim_separators_optional_1:
					// traverse syntax tree node associated with production
					// dim-separators-optional: %empty

				break;
				case dim_separators_optional.production_kind.g_dim_separators_optional_2:
					// traverse syntax tree node associated with production
					// dim-separators-optional: dim-separators

						TraverseCommon (p_dim_separators_optional.m_dim_separators);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_dim_separators_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule dim-separators-optional

		//
		// create syntax tree node associated with production
		// dim-separators-optional: %empty

		//

		public dim_separators_optional dim_separators_optional_1 ()
		{
			dim_separators_optional p_dim_separators_optional_ref = new dim_separators_optional();
			Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dim_separators_optional.production_kind.g_dim_separators_optional_1, p_dim_separators_optional_ref);
			return p_dim_separators_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// dim-separators-optional: dim-separators

		//

		public dim_separators_optional dim_separators_optional_2 (dim_separators p_dim_separators)
		{
			dim_separators_optional p_dim_separators_optional_ref = new dim_separators_optional(p_dim_separators);
			p_dim_separators.parent = p_dim_separators_optional_ref;
			Raise_dim_separators_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dim_separators_optional.production_kind.g_dim_separators_optional_2, p_dim_separators_optional_ref);
			return p_dim_separators_optional_ref;
		}
		#endregion
	};
}
