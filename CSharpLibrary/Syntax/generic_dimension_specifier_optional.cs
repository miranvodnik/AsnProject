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
	// class associated with syntax rule generic-dimension-specifier-optional
	//

	[DataContract]
	public class	generic_dimension_specifier_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule generic-dimension-specifier-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule generic-dimension-specifier-optional
		{
			g_generic_dimension_specifier_optional_1 = 1,	// %empty

			g_generic_dimension_specifier_optional_2 = 2,	// generic-dimension-specifier

		};
		#endregion
		#region production markers associated with the syntax rule generic-dimension-specifier-optional

		// markers associated with production: generic-dimension-specifier-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: generic-dimension-specifier-optional -> generic-dimension-specifier

		public enum production_marker_2 : ushort
		{
			m_generic_dimension_specifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule generic-dimension-specifier-optional

		// Constructor declaration(s) associated with production(s) of syntax rule generic-dimension-specifier-optional

		//
		// Constructor associated with the following production(s)
		// generic-dimension-specifier-optional -> %empty

		//

		public generic_dimension_specifier_optional () : base ((uint) ProductionID._generic_dimension_specifier_optional_ID, (uint) production_kind.g_generic_dimension_specifier_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// generic-dimension-specifier-optional -> generic-dimension-specifier

		//

		public generic_dimension_specifier_optional (generic_dimension_specifier p_generic_dimension_specifier) : base ((uint) ProductionID._generic_dimension_specifier_optional_ID, (uint) production_kind.g_generic_dimension_specifier_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_generic_dimension_specifier = p_generic_dimension_specifier;
		}

		// Copy constructor

		public generic_dimension_specifier_optional (generic_dimension_specifier_optional p_generic_dimension_specifier_optional) : base (p_generic_dimension_specifier_optional.id, p_generic_dimension_specifier_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_generic_dimension_specifier_optional.appInfo;
			switch ((production_kind) p_generic_dimension_specifier_optional.kind)
			{
				case production_kind.g_generic_dimension_specifier_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_generic_dimension_specifier_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_generic_dimension_specifier = (p_generic_dimension_specifier_optional.m_generic_dimension_specifier != null) ? new generic_dimension_specifier (p_generic_dimension_specifier_optional.m_generic_dimension_specifier) : null) != null) m_generic_dimension_specifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "generic_dimension_specifier_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new generic_dimension_specifier_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_generic_dimension_specifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule generic-dimension-specifier-optional

		// Content changing function(s) associated with production(s) of syntax rule generic-dimension-specifier-optional

		//
		// Content changing function associated with following production(s)
		// generic-dimension-specifier-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_generic_dimension_specifier_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// generic-dimension-specifier-optional -> generic-dimension-specifier

		//

		public void change(generic_dimension_specifier p_generic_dimension_specifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_generic_dimension_specifier_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_generic_dimension_specifier = p_generic_dimension_specifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule generic-dimension-specifier-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_generic_dimension_specifier != null) && m_generic_dimension_specifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule generic-dimension-specifier-optional

		//
		// emit production tree node associated with any production of syntax rule generic-dimension-specifier-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_generic_dimension_specifier_optional_1:
					// emit syntax tree node associated with production
					// generic-dimension-specifier-optional: %empty

				break;
				case production_kind.g_generic_dimension_specifier_optional_2:
					// emit syntax tree node associated with production
					// generic-dimension-specifier-optional: generic-dimension-specifier

					s += m_generic_dimension_specifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule generic-dimension-specifier-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "generic_dimension_specifier_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_generic_dimension_specifier_optional_1:
					// emit syntax tree node associated with production
					// generic-dimension-specifier-optional: %empty

				break;
				case production_kind.g_generic_dimension_specifier_optional_2:
					// emit syntax tree node associated with production
					// generic-dimension-specifier-optional: generic-dimension-specifier

					s += m_generic_dimension_specifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule generic-dimension-specifier-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			generic_dimension_specifier_optional.production_kind kind = (generic_dimension_specifier_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: %empty

				break;
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_2:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: generic-dimension-specifier

						m_generic_dimension_specifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_generic_dimension_specifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule generic-dimension-specifier-optional
		//

		public void _init ()
		{
			m_generic_dimension_specifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule generic-dimension-specifier-optional

		// counter of all nodes associated with syntax rule generic-dimension-specifier-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule generic-dimension-specifier-optional
		[DataMember (Name = "m_generic_dimension_specifier")] public generic_dimension_specifier m_generic_dimension_specifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule generic-dimension-specifier-optional

		// delegate function (callback) prototype associated with syntax rule generic-dimension-specifier-optional
		public delegate bool generic_dimension_specifier_optional_Callback (SyntaxTreeCallbackReason reason, generic_dimension_specifier_optional.production_kind kind, generic_dimension_specifier_optional p_generic_dimension_specifier_optional);

		// event associated with syntax rule generic-dimension-specifier-optional
		public event generic_dimension_specifier_optional_Callback generic_dimension_specifier_optional_Event;

		// event trigger associated with syntax rule generic-dimension-specifier-optional
		public bool Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason reason, generic_dimension_specifier_optional.production_kind kind, generic_dimension_specifier_optional p_generic_dimension_specifier_optional)
		{
			bool? status = generic_dimension_specifier_optional_Event?.Invoke (reason, kind, p_generic_dimension_specifier_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule generic-dimension-specifier-optional
		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier-optional
		//

		public void Traverse (generic_dimension_specifier_optional p_generic_dimension_specifier_optional)
		{
			if (p_generic_dimension_specifier_optional.isLocked())
				return;
			p_generic_dimension_specifier_optional.dolock();
			generic_dimension_specifier_optional.production_kind kind = (generic_dimension_specifier_optional.production_kind) p_generic_dimension_specifier_optional.kind;
			p_generic_dimension_specifier_optional.turn_reset ();
			if (Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_generic_dimension_specifier_optional))
			switch (kind)
			{
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: %empty

				break;
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_2:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: generic-dimension-specifier

					if (Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_generic_dimension_specifier_optional))
						Traverse (p_generic_dimension_specifier_optional.m_generic_dimension_specifier);
					p_generic_dimension_specifier_optional.turn_inc ();
					Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_generic_dimension_specifier_optional);
				break;
			}
			Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_generic_dimension_specifier_optional);
			p_generic_dimension_specifier_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule generic-dimension-specifier-optional
		//

		public void TraverseCommon (generic_dimension_specifier_optional p_generic_dimension_specifier_optional)
		{
			generic_dimension_specifier_optional.production_kind kind = (generic_dimension_specifier_optional.production_kind) p_generic_dimension_specifier_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_generic_dimension_specifier_optional))
			switch (kind)
			{
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_1:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: %empty

				break;
				case generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_2:
					// traverse syntax tree node associated with production
					// generic-dimension-specifier-optional: generic-dimension-specifier

						TraverseCommon (p_generic_dimension_specifier_optional.m_generic_dimension_specifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_generic_dimension_specifier_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule generic-dimension-specifier-optional

		//
		// create syntax tree node associated with production
		// generic-dimension-specifier-optional: %empty

		//

		public generic_dimension_specifier_optional generic_dimension_specifier_optional_1 ()
		{
			generic_dimension_specifier_optional p_generic_dimension_specifier_optional_ref = new generic_dimension_specifier_optional();
			Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_1, p_generic_dimension_specifier_optional_ref);
			return p_generic_dimension_specifier_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// generic-dimension-specifier-optional: generic-dimension-specifier

		//

		public generic_dimension_specifier_optional generic_dimension_specifier_optional_2 (generic_dimension_specifier p_generic_dimension_specifier)
		{
			generic_dimension_specifier_optional p_generic_dimension_specifier_optional_ref = new generic_dimension_specifier_optional(p_generic_dimension_specifier);
			p_generic_dimension_specifier.parent = p_generic_dimension_specifier_optional_ref;
			Raise_generic_dimension_specifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, generic_dimension_specifier_optional.production_kind.g_generic_dimension_specifier_optional_2, p_generic_dimension_specifier_optional_ref);
			return p_generic_dimension_specifier_optional_ref;
		}
		#endregion
	};
}
