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
	// class associated with syntax rule variance-annotation-optional
	//

	[DataContract]
	public class	variance_annotation_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variance-annotation-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variance-annotation-optional
		{
			g_variance_annotation_optional_1 = 1,	// %empty

			g_variance_annotation_optional_2 = 2,	// variance-annotation

		};
		#endregion
		#region production markers associated with the syntax rule variance-annotation-optional

		// markers associated with production: variance-annotation-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: variance-annotation-optional -> variance-annotation

		public enum production_marker_2 : ushort
		{
			m_variance_annotation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variance-annotation-optional

		// Constructor declaration(s) associated with production(s) of syntax rule variance-annotation-optional

		//
		// Constructor associated with the following production(s)
		// variance-annotation-optional -> %empty

		//

		public variance_annotation_optional () : base ((uint) ProductionID._variance_annotation_optional_ID, (uint) production_kind.g_variance_annotation_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// variance-annotation-optional -> variance-annotation

		//

		public variance_annotation_optional (variance_annotation p_variance_annotation) : base ((uint) ProductionID._variance_annotation_optional_ID, (uint) production_kind.g_variance_annotation_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variance_annotation = p_variance_annotation;
		}

		// Copy constructor

		public variance_annotation_optional (variance_annotation_optional p_variance_annotation_optional) : base (p_variance_annotation_optional.id, p_variance_annotation_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variance_annotation_optional.appInfo;
			switch ((production_kind) p_variance_annotation_optional.kind)
			{
				case production_kind.g_variance_annotation_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_variance_annotation_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variance_annotation = (p_variance_annotation_optional.m_variance_annotation != null) ? new variance_annotation (p_variance_annotation_optional.m_variance_annotation) : null) != null) m_variance_annotation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variance_annotation_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variance_annotation_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_variance_annotation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variance-annotation-optional

		// Content changing function(s) associated with production(s) of syntax rule variance-annotation-optional

		//
		// Content changing function associated with following production(s)
		// variance-annotation-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_variance_annotation_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variance-annotation-optional -> variance-annotation

		//

		public void change(variance_annotation p_variance_annotation)
		{
			_init ();
			this.kind = (uint) production_kind.g_variance_annotation_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variance_annotation = p_variance_annotation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variance-annotation-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_variance_annotation != null) && m_variance_annotation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variance-annotation-optional

		//
		// emit production tree node associated with any production of syntax rule variance-annotation-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variance_annotation_optional_1:
					// emit syntax tree node associated with production
					// variance-annotation-optional: %empty

				break;
				case production_kind.g_variance_annotation_optional_2:
					// emit syntax tree node associated with production
					// variance-annotation-optional: variance-annotation

					s += m_variance_annotation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variance-annotation-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variance_annotation_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variance_annotation_optional_1:
					// emit syntax tree node associated with production
					// variance-annotation-optional: %empty

				break;
				case production_kind.g_variance_annotation_optional_2:
					// emit syntax tree node associated with production
					// variance-annotation-optional: variance-annotation

					s += m_variance_annotation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variance-annotation-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variance_annotation_optional.production_kind kind = (variance_annotation_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_1:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: %empty

				break;
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_2:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: variance-annotation

						m_variance_annotation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_variance_annotation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variance-annotation-optional
		//

		public void _init ()
		{
			m_variance_annotation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variance-annotation-optional

		// counter of all nodes associated with syntax rule variance-annotation-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variance-annotation-optional
		[DataMember (Name = "m_variance_annotation")] public variance_annotation m_variance_annotation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variance-annotation-optional

		// delegate function (callback) prototype associated with syntax rule variance-annotation-optional
		public delegate bool variance_annotation_optional_Callback (SyntaxTreeCallbackReason reason, variance_annotation_optional.production_kind kind, variance_annotation_optional p_variance_annotation_optional);

		// event associated with syntax rule variance-annotation-optional
		public event variance_annotation_optional_Callback variance_annotation_optional_Event;

		// event trigger associated with syntax rule variance-annotation-optional
		public bool Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason reason, variance_annotation_optional.production_kind kind, variance_annotation_optional p_variance_annotation_optional)
		{
			bool? status = variance_annotation_optional_Event?.Invoke (reason, kind, p_variance_annotation_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variance-annotation-optional
		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation-optional
		//

		public void Traverse (variance_annotation_optional p_variance_annotation_optional)
		{
			if (p_variance_annotation_optional.isLocked())
				return;
			p_variance_annotation_optional.dolock();
			variance_annotation_optional.production_kind kind = (variance_annotation_optional.production_kind) p_variance_annotation_optional.kind;
			p_variance_annotation_optional.turn_reset ();
			if (Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variance_annotation_optional))
			switch (kind)
			{
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_1:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: %empty

				break;
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_2:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: variance-annotation

					if (Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variance_annotation_optional))
						Traverse (p_variance_annotation_optional.m_variance_annotation);
					p_variance_annotation_optional.turn_inc ();
					Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variance_annotation_optional);
				break;
			}
			Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variance_annotation_optional);
			p_variance_annotation_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation-optional
		//

		public void TraverseCommon (variance_annotation_optional p_variance_annotation_optional)
		{
			variance_annotation_optional.production_kind kind = (variance_annotation_optional.production_kind) p_variance_annotation_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variance_annotation_optional))
			switch (kind)
			{
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_1:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: %empty

				break;
				case variance_annotation_optional.production_kind.g_variance_annotation_optional_2:
					// traverse syntax tree node associated with production
					// variance-annotation-optional: variance-annotation

						TraverseCommon (p_variance_annotation_optional.m_variance_annotation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variance_annotation_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variance-annotation-optional

		//
		// create syntax tree node associated with production
		// variance-annotation-optional: %empty

		//

		public variance_annotation_optional variance_annotation_optional_1 ()
		{
			variance_annotation_optional p_variance_annotation_optional_ref = new variance_annotation_optional();
			Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variance_annotation_optional.production_kind.g_variance_annotation_optional_1, p_variance_annotation_optional_ref);
			return p_variance_annotation_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// variance-annotation-optional: variance-annotation

		//

		public variance_annotation_optional variance_annotation_optional_2 (variance_annotation p_variance_annotation)
		{
			variance_annotation_optional p_variance_annotation_optional_ref = new variance_annotation_optional(p_variance_annotation);
			p_variance_annotation.parent = p_variance_annotation_optional_ref;
			Raise_variance_annotation_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variance_annotation_optional.production_kind.g_variance_annotation_optional_2, p_variance_annotation_optional_ref);
			return p_variance_annotation_optional_ref;
		}
		#endregion
	};
}
